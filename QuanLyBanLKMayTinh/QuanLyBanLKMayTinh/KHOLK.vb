Imports Microsoft.Data.SqlClient

Public Class KHOLK
    ' Chuỗi kết nối đến SQL Server Express
    Private connectionString As String = "Server=LAPTOP-O4OBN4QF\SQLEXPRESS;Database=QuanLyBanLKPC;Trusted_Connection=True;TrustServerCertificate=True;"

    Private Sub KHOLK_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Thiết lập Interval cho Timer là 1000ms (1 giây)
        tmrGio.Interval = 10

        Using conn As New SqlConnection(connectionString)
            Dim cmd As New SqlCommand("SELECT * FROM KHACHHANG", conn)
            Dim adapter As New SqlDataAdapter(cmd)
            Dim table As New DataTable()
            adapter.Fill(table)
            dgvLK.DataSource = table
        End Using
        ' Bắt đầu Timer
        tmrGio.Start()
        LoadLinhKien()
    End Sub
    Private Sub tmrGio_Tick(sender As Object, e As EventArgs) Handles tmrGio.Tick
        ' Hiển thị giờ hiện tại trên Label (định dạng giờ, phút, giây)
        lblTime.Text = DateTime.Now.ToString("HH:mm:ss")
    End Sub

    Private Sub LoadLinhKien()
        Dim query As String = "SELECT * FROM LINHKIEN"
        Dim table As New DataTable()
        Using conn As New SqlConnection(connectionString)
            Try
                conn.Open()
                Dim adapter As New SqlDataAdapter(query, conn)
                adapter.Fill(table)
                dgvLK.DataSource = table
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message)
            End Try
        End Using
    End Sub
    Private Sub btnTHOAT_Click(sender As Object, e As EventArgs) Handles btnTHOAT.Click
        Close()
    End Sub
    Private Sub ResetForm()
        txtMaLK.Clear()
        txtTenSP.Clear()
        cmbLoai.SelectedIndex = -1
        txtHangSX.Clear()
        txtGia.Clear()
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "INSERT INTO LINHKIEN (MA_LK, Ten_LK, Loai, Hang_SX, Gia_LK) VALUES (@MA_LK, @Ten_LK, @Loai, @Hang_SX, @Gia_LK)"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@MA_LK", txtMaLK.Text.Trim())
                    cmd.Parameters.AddWithValue("@Ten_LK", txtTenSP.Text.Trim())
                    cmd.Parameters.AddWithValue("@Loai", cmbLoai.Text.Trim())
                    cmd.Parameters.AddWithValue("@Hang_SX", txtHangSX.Text.Trim())
                    cmd.Parameters.AddWithValue("@Gia_LK", Convert.ToInt32(txtGia.Text.Trim()))
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Thêm linh kiện thành công!")
            LoadLinhKien()
            ResetForm()
        Catch ex As Exception
            MessageBox.Show("Lỗi khi thêm: " & ex.Message)
        End Try
    End Sub


    Private Sub dgvLK_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvLK.CellClick
        If e.RowIndex >= 0 Then ' Đảm bảo không phải header
            Dim row As DataGridViewRow = dgvLK.Rows(e.RowIndex)

            txtMaLK.Text = row.Cells("MA_LK").Value.ToString()
            txtTenSP.Text = row.Cells("Ten_LK").Value.ToString()
            cmbLoai.Text = row.Cells("Loai").Value.ToString()
            txtHangSX.Text = row.Cells("Hang_SX").Value.ToString()
            txtGia.Text = row.Cells("Gia_LK").Value.ToString()
        End If
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "UPDATE LINHKIEN SET Ten_LK=@Ten_LK, Loai=@Loai, Hang_SX=@Hang_SX, Gia_LK=@Gia_LK WHERE MA_LK=@MA_LK"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@MA_LK", txtMaLK.Text.Trim())
                    cmd.Parameters.AddWithValue("@Ten_LK", txtTenSP.Text.Trim())
                    cmd.Parameters.AddWithValue("@Loai", cmbLoai.Text.Trim())
                    cmd.Parameters.AddWithValue("@Hang_SX", txtHangSX.Text.Trim())
                    cmd.Parameters.AddWithValue("@Gia_LK", Convert.ToInt32(txtGia.Text.Trim()))
                    Dim rows = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        MessageBox.Show("Cập nhật linh kiện thành công!")
                        LoadLinhKien()
                        ResetForm()
                    Else
                        MessageBox.Show("Không tìm thấy mã linh kiện cần sửa.")
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi sửa: " & ex.Message)
        End Try
    End Sub
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If txtMaLK.Text = "" Then
            MessageBox.Show("Vui lòng nhập hoặc chọn mã linh kiện để xoá.")
            Return
        End If

        Dim confirm = MessageBox.Show("Bạn có chắc muốn xoá linh kiện này?", "Xác nhận xoá", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirm = DialogResult.No Then Return

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "DELETE FROM LINHKIEN WHERE MA_LK=@MA_LK"
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@MA_LK", txtMaLK.Text.Trim())
                    Dim rows = cmd.ExecuteNonQuery()
                    If rows > 0 Then
                        MessageBox.Show("Xoá linh kiện thành công!")
                        LoadLinhKien()
                        ResetForm()
                    Else
                        MessageBox.Show("Không tìm thấy mã linh kiện cần xoá.")
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi xoá: " & ex.Message)
        End Try
    End Sub

End Class