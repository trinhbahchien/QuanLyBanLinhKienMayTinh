Imports System.Drawing.Printing
Imports Microsoft.Data.SqlClient

Public Class HOADON
    Dim WithEvents pd As New PrintDocument()
    ' Chuỗi kết nối SQL Server
    Private connectionString As String = "Data Source=LAPTOP-O4OBN4QF\SQLEXPRESS;Initial Catalog=QuanLyBanLKPC;Integrated Security=True;TrustServerCertificate=True"

    ' === FORM EVENTS ===

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadHoaDon()
        dgvCTHD.DataSource = Nothing ' Reset dgvCTHD khi mở form
        ResetForm()
    End Sub

    Private Sub btnTHOAT_Click(sender As Object, e As EventArgs) Handles btnTHOAT.Click
        Close()
    End Sub

    Private Sub dgvHOADON_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvHOADON.CellClick
        If e.RowIndex < 0 Then Return ' Tránh chọn header hoặc dòng không hợp lệ

        Dim rowHD As DataGridViewRow = dgvHOADON.Rows(e.RowIndex)

        ' Hàm lấy giá trị an toàn
        Dim SafeGetString = Function(cell As DataGridViewCell) As String
                                If cell.Value Is Nothing OrElse IsDBNull(cell.Value) Then
                                    Return String.Empty
                                Else
                                    Return cell.Value.ToString()
                                End If
                            End Function

        Dim SafeGetDate = Function(cell As DataGridViewCell, defaultDate As Date) As Date
                              If cell.Value Is Nothing OrElse IsDBNull(cell.Value) Then
                                  Return defaultDate
                              Else
                                  Return Convert.ToDateTime(cell.Value)
                              End If
                          End Function

        ' Điền dữ liệu hóa đơn lên TextBox
        txtMAHD.Text = SafeGetString(rowHD.Cells("MA_HD"))
        txtMANV.Text = SafeGetString(rowHD.Cells("MA_NV"))
        txtMAKH.Text = SafeGetString(rowHD.Cells("MA_KH"))
        txtDiaChi.Text = SafeGetString(rowHD.Cells("Dia_Chi"))
        txtSDT.Text = SafeGetString(rowHD.Cells("SDT"))
        txtDonGia.Text = SafeGetString(rowHD.Cells("Don_gia"))
        dtpNgayXuatHD.Value = SafeGetDate(rowHD.Cells("Ngay_Xuat_HD"), DateTime.Now)

        ' Load chi tiết hóa đơn theo mã hóa đơn
        LoadCTHD(txtMAHD.Text)

        ' Nếu có dữ liệu chi tiết thì điền lên textbox chi tiết
        If dgvCTHD.Rows.Count > 0 Then
            Dim rowCTHD As DataGridViewRow = dgvCTHD.Rows(0)
            txtMALK.Text = SafeGetString(rowCTHD.Cells("MA_LK"))
            txtTenLK.Text = SafeGetString(rowCTHD.Cells("Ten_LK"))
            txtHangSX.Text = SafeGetString(rowCTHD.Cells("Hang_SX"))
            txtSL.Text = SafeGetString(rowCTHD.Cells("So_Luong"))
            txtGiaLK.Text = SafeGetString(rowCTHD.Cells("Gia_LK"))
            txtUuDai.Text = SafeGetString(rowCTHD.Cells("Uu_Dai"))
            txtTong.Text = SafeGetString(rowCTHD.Cells("Tong"))
            txtHoVaTen.Text = SafeGetString(rowCTHD.Cells("Ho_Va_Ten_KH"))
        Else
            ClearDetailFields()
        End If
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If dgvHOADON.SelectedRows.Count = 0 Then
            MessageBox.Show("Vui lòng chọn mã hóa đơn để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim maHD As String = dgvHOADON.SelectedRows(0).Cells("MA_HD").Value.ToString()

        Dim confirm = MessageBox.Show($"Bạn có chắc muốn xóa hóa đơn {maHD} và tất cả chi tiết liên quan?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm = DialogResult.No Then Return

        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Dim transaction = conn.BeginTransaction()

            Try
                ' Xóa chi tiết hóa đơn
                Using cmdCTHD As New SqlCommand("DELETE FROM CTHD WHERE MA_HD = @MA_HD", conn, transaction)
                    cmdCTHD.Parameters.AddWithValue("@MA_HD", maHD)
                    cmdCTHD.ExecuteNonQuery()
                End Using

                ' Xóa hóa đơn
                Using cmdHD As New SqlCommand("DELETE FROM HOADON WHERE MA_HD = @MA_HD", conn, transaction)
                    cmdHD.Parameters.AddWithValue("@MA_HD", maHD)
                    cmdHD.ExecuteNonQuery()
                End Using

                transaction.Commit()

                MessageBox.Show($"Xóa hóa đơn {maHD} thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)

                LoadHoaDon()
                dgvCTHD.DataSource = Nothing
                ResetForm()
            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("Lỗi khi xóa: " & ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Using conn As New SqlConnection(connectionString)
            Dim query As String = "UPDATE HOADON SET MA_NV=@MA_NV, MA_KH=@MA_KH, Ngay_Xuat_HD=@Ngay_Xuat_HD, Dia_Chi=@Dia_Chi, SDT=@SDT, Don_gia=@Don_gia WHERE MA_HD=@MA_HD"
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@MA_HD", txtMAHD.Text)
                cmd.Parameters.AddWithValue("@MA_NV", txtMANV.Text)
                cmd.Parameters.AddWithValue("@MA_KH", txtMAKH.Text)
                cmd.Parameters.AddWithValue("@Ngay_Xuat_HD", dtpNgayXuatHD.Value)
                cmd.Parameters.AddWithValue("@Dia_Chi", txtDiaChi.Text)
                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text)
                cmd.Parameters.AddWithValue("@Don_gia", If(String.IsNullOrEmpty(txtDonGia.Text), DBNull.Value, Convert.ToInt32(txtDonGia.Text)))

                conn.Open()
                Try
                    Dim rowsAffected = cmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show("Cập nhật hóa đơn thành công!")
                        LoadHoaDon()
                    Else
                        MessageBox.Show("Không tìm thấy hóa đơn cần sửa!")
                    End If
                Catch ex As Exception
                    MessageBox.Show("Lỗi khi cập nhật hóa đơn: " & ex.Message)
                End Try
            End Using
        End Using

        ResetForm()
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "INSERT INTO CTHD (MA_HD, MA_LK, MA_KH, MA_NV, Ho_Va_Ten_KH, Ten_LK, Hang_SX, Ngay_Xuat_HD, So_Luong, Gia_LK, Don_gia, Uu_Dai, Tong) " &
                                  "VALUES (@MA_HD, @MA_LK, @MA_KH, @MA_NV, @Ho_Va_Ten_KH, @Ten_LK, @Hang_SX, @Ngay_Xuat_HD, @So_Luong, @Gia_LK, @Don_gia, @Uu_Dai, @Tong)"

                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@MA_HD", txtMAHD.Text.Trim())
                    cmd.Parameters.AddWithValue("@MA_LK", txtMALK.Text.Trim())
                    cmd.Parameters.AddWithValue("@MA_KH", txtMAKH.Text.Trim())
                    cmd.Parameters.AddWithValue("@MA_NV", txtMANV.Text.Trim())
                    cmd.Parameters.AddWithValue("@Ho_Va_Ten_KH", txtHoVaTen.Text.Trim())
                    cmd.Parameters.AddWithValue("@Ten_LK", txtTenLK.Text.Trim())
                    cmd.Parameters.AddWithValue("@Hang_SX", txtHangSX.Text.Trim())
                    cmd.Parameters.AddWithValue("@Ngay_Xuat_HD", dtpNgayXuatHD.Value.Date)
                    cmd.Parameters.AddWithValue("@So_Luong", Convert.ToInt32(txtSL.Text.Trim()))
                    cmd.Parameters.AddWithValue("@Gia_LK", Convert.ToInt32(txtGiaLK.Text.Trim()))
                    cmd.Parameters.AddWithValue("@Don_gia", Convert.ToInt32(txtDonGia.Text.Trim()))
                    cmd.Parameters.AddWithValue("@Uu_Dai", txtUuDai.Text.Trim())
                    cmd.Parameters.AddWithValue("@Tong", Convert.ToInt32(txtTong.Text.Trim()))

                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Thêm chi tiết hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Load lại danh sách hóa đơn sau khi thêm
            LoadHoaDon()

            ' Load lại chi tiết hóa đơn mới thêm
            LoadCTHD(txtMAHD.Text)

            ' Reset form nếu muốn (nếu không muốn xóa dữ liệu đang hiển thị thì có thể bỏ dòng này)
            ResetForm()

        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm chi tiết hóa đơn: " & ex.Message)
        End Try
    End Sub


    ' === FUNCTIONS ===

    ' Load danh sách hóa đơn lên dgvHOADON
    Private Sub LoadHoaDon()
        Dim query As String = "SELECT * FROM HOADON"
        Try
            Using conn As New SqlConnection(connectionString)
                Using cmd As New SqlCommand(query, conn)
                    Dim adapter As New SqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvHOADON.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi load dữ liệu hóa đơn: " & ex.Message)
        End Try
    End Sub

    ' Load chi tiết hóa đơn theo mã hóa đơn
    Private Sub LoadCTHD(maHD As String)
        Dim query As String = "SELECT * FROM CTHD WHERE MA_HD = @MA_HD"
        Try
            Using conn As New SqlConnection(connectionString)
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@MA_HD", maHD)
                    Dim adapter As New SqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvCTHD.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi load chi tiết hóa đơn: " & ex.Message)
        End Try
    End Sub

    ' Xóa trắng toàn bộ textbox và datetimepicker (dùng cho reset form)
    Private Sub ResetForm()
        txtMAHD.Clear()
        txtMAKH.Clear()
        txtMANV.Clear()
        txtMALK.Clear()
        txtHoVaTen.Clear()
        txtTenLK.Clear()
        txtHangSX.Clear()
        txtSDT.Clear()
        txtDiaChi.Clear()
        txtSL.Clear()
        txtGiaLK.Clear()
        txtDonGia.Clear()
        txtUuDai.Clear()
        txtTong.Clear()
        dtpNgayXuatHD.Value = DateTime.Now
        dgvCTHD.DataSource = Nothing
    End Sub

    ' Xóa trắng các textbox chi tiết khi không có chi tiết nào
    Private Sub ClearDetailFields()
        txtMALK.Clear()
        txtTenLK.Clear()
        txtHangSX.Clear()
        txtSL.Clear()
        txtGiaLK.Clear()
        txtUuDai.Clear()
        txtTong.Clear()
        txtHoVaTen.Clear()
    End Sub

    ' Kiểm tra mã hóa đơn có tồn tại không
    Private Function KiemTraMaHDTonTai(maHD As String) As Boolean
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Dim query As String = "SELECT COUNT(*) FROM HOADON WHERE MA_HD = @MA_HD"
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@MA_HD", maHD)
                Dim count = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            End Using
        End Using
    End Function

    Private WithEvents PrintDocument1 As New Printing.PrintDocument

    Private Sub btnXuat_Click(sender As Object, e As EventArgs) Handles btnXuat.Click
        ' Kiểm tra dữ liệu bắt buộc (ví dụ Mã HĐ, Mã KH, Mã LK,...)
        If String.IsNullOrWhiteSpace(txtMAHD.Text) OrElse
       String.IsNullOrWhiteSpace(txtMAKH.Text) OrElse
       String.IsNullOrWhiteSpace(txtMALK.Text) OrElse
       String.IsNullOrWhiteSpace(txtTenLK.Text) Then
            MessageBox.Show("Không có dữ liệu để in hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Gọi hộp xem trước in
        ppdXuatHD.Document = PrintDocument1
        ppdXuatHD.ShowDialog()
    End Sub

    Private Sub PrintDocument1_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim fontTitle As New Font("Arial", 14, FontStyle.Bold)
        Dim fontHeader As New Font("Arial", 10, FontStyle.Bold)
        Dim fontNormal As New Font("Arial", 10)
        Dim brush As Brush = Brushes.Black
        Dim y As Integer = 50
        Dim lineHeight As Integer = fontNormal.Height + 5
        Dim x As Integer = 50

        ' In tiêu đề
        e.Graphics.DrawString("HÓA ĐƠN BÁN HÀNG", fontTitle, brush, x + 150, y)
        y += 40

        ' In thông tin hóa đơn (ví dụ lấy từ TextBox)
        e.Graphics.DrawString("Mã HĐ: " & txtMAHD.Text, fontNormal, brush, x, y)
        e.Graphics.DrawString("Ngày xuất: " & dtpNgayXuatHD.Value.ToShortDateString(), fontNormal, brush, x + 250, y)
        y += lineHeight
        e.Graphics.DrawString("Mã KH: " & txtMAKH.Text, fontNormal, brush, x, y)
        e.Graphics.DrawString("SĐT: " & txtSDT.Text, fontNormal, brush, x + 250, y)
        y += lineHeight
        e.Graphics.DrawString("Địa chỉ: " & txtDiaChi.Text, fontNormal, brush, x, y)
        y += lineHeight + 10

        ' Định vị trí các cột
        Dim colMaLK As Integer = x
        Dim colTenLK As Integer = colMaLK + 70
        Dim colHangSX As Integer = colTenLK + 150
        Dim colSoLuong As Integer = colHangSX + 130
        Dim colDonGia As Integer = colSoLuong + 90
        Dim colUuDai As Integer = colDonGia + 110
        Dim colThanhTien As Integer = colUuDai + 90
        Dim colHeights As Integer = lineHeight + 2

        ' In tiêu đề cột
        e.Graphics.DrawString("Mã LK", fontHeader, brush, colMaLK + 5, y + 3)
        e.Graphics.DrawString("Tên LK", fontHeader, brush, colTenLK + 5, y + 3)
        e.Graphics.DrawString("Hãng SX", fontHeader, brush, colHangSX + 5, y + 3)
        e.Graphics.DrawString("Số lượng", fontHeader, brush, colSoLuong + 5, y + 3)
        e.Graphics.DrawString("Đơn giá", fontHeader, brush, colDonGia + 5, y + 3)
        e.Graphics.DrawString("Ưu đãi", fontHeader, brush, colUuDai + 5, y + 3)
        e.Graphics.DrawString("Thành tiền", fontHeader, brush, colThanhTien + 5, y + 3)

        ' Vẽ khung tiêu đề cột
        e.Graphics.DrawRectangle(Pens.Black, colMaLK, y, 70, colHeights)
        e.Graphics.DrawRectangle(Pens.Black, colTenLK, y, 150, colHeights)
        e.Graphics.DrawRectangle(Pens.Black, colHangSX, y, 130, colHeights)
        e.Graphics.DrawRectangle(Pens.Black, colSoLuong, y, 90, colHeights)
        e.Graphics.DrawRectangle(Pens.Black, colDonGia, y, 110, colHeights)
        e.Graphics.DrawRectangle(Pens.Black, colUuDai, y, 90, colHeights)
        e.Graphics.DrawRectangle(Pens.Black, colThanhTien, y, 100, colHeights)

        y += colHeights

        ' Tạo định dạng căn phải cho cột số
        Dim sfRight As New StringFormat()
        sfRight.Alignment = StringAlignment.Far

        ' In dữ liệu từng dòng và vẽ bảng
        For Each row As DataGridViewRow In dgvCTHD.Rows
            If Not row.IsNewRow Then
                Dim maLK As String = If(row.Cells("MA_LK").Value, "").ToString()
                Dim tenLK As String = If(row.Cells("Ten_LK").Value, "").ToString()
                Dim hangSX As String = If(row.Cells("Hang_SX").Value, "").ToString()
                Dim soLuong As String = If(row.Cells("So_Luong").Value, "").ToString()
                Dim donGia As String = If(row.Cells("Don_gia").Value, "").ToString()
                Dim uuDai As String = If(row.Cells("Uu_Dai").Value, "").ToString()
                Dim thanhTien As String = If(row.Cells("Tong").Value, "").ToString()

                ' Vẽ ô cho từng cột
                e.Graphics.DrawRectangle(Pens.Black, colMaLK, y, 70, colHeights)
                e.Graphics.DrawRectangle(Pens.Black, colTenLK, y, 150, colHeights)
                e.Graphics.DrawRectangle(Pens.Black, colHangSX, y, 130, colHeights)
                e.Graphics.DrawRectangle(Pens.Black, colSoLuong, y, 90, colHeights)
                e.Graphics.DrawRectangle(Pens.Black, colDonGia, y, 110, colHeights)
                e.Graphics.DrawRectangle(Pens.Black, colUuDai, y, 90, colHeights)
                e.Graphics.DrawRectangle(Pens.Black, colThanhTien, y, 100, colHeights)

                ' In các cột text canh trái
                e.Graphics.DrawString(maLK, fontNormal, brush, colMaLK + 5, y + 3)
                e.Graphics.DrawString(tenLK, fontNormal, brush, colTenLK + 5, y + 3)
                e.Graphics.DrawString(hangSX, fontNormal, brush, colHangSX + 5, y + 3)

                ' In các cột số canh phải
                e.Graphics.DrawString(soLuong, fontNormal, brush, New RectangleF(colSoLuong + 5, y + 3, 80, lineHeight), sfRight)
                e.Graphics.DrawString(donGia, fontNormal, brush, New RectangleF(colDonGia + 5, y + 3, 100, lineHeight), sfRight)
                e.Graphics.DrawString(uuDai, fontNormal, brush, New RectangleF(colUuDai + 5, y + 3, 80, lineHeight), sfRight)
                e.Graphics.DrawString(thanhTien, fontNormal, brush, New RectangleF(colThanhTien + 5, y + 3, 90, lineHeight), sfRight)

                y += colHeights
            End If
        Next

        y += 20
        e.Graphics.DrawLine(Pens.Black, x, y, colThanhTien + 100, y)
        y += 10
        e.Graphics.DrawString("Tổng tiền: " & txtTong.Text, fontHeader, brush, colThanhTien + 50, y, sfRight)
    End Sub
End Class
