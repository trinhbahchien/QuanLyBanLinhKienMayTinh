' Import thư viện cần thiết
Imports System.Data
Imports System.Globalization
Imports System.Threading
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Button
Imports Microsoft.Data.SqlClient

Public Class NHANSU

    ' Chuỗi kết nối đến SQL Server Express
    Private connectionString As String = "Server=LAPTOP-O4OBN4QF\SQLEXPRESS;Database=QuanLyBanLKPC;Trusted_Connection=True;TrustServerCertificate=True;"

    ' Khi form load, gọi hàm LoadNhanSu để lấy dữ liệu
    Private Sub NHANSU_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadNhanSu()
        ' Thiết lập Interval cho Timer là 1000ms (1 giây)
        tmrGio.Interval = 10

        ' Bắt đầu Timer
        tmrGio.Start()

        ' Cài đặt DateTimePicker để hiển thị định dạng ngày tháng
        dtpNgaySinh.Format = DateTimePickerFormat.Custom
        dtpNgaySinh.CustomFormat = "dd/MM/yyyy"

        dtpNgayVaoLam.Format = DateTimePickerFormat.Custom
        dtpNgayVaoLam.CustomFormat = "dd/MM/yyyy"
    End Sub

    ' Hàm lấy dữ liệu từ bảng NHANSU và hiển thị vào dgvNS
    Private Sub LoadNhanSu()
        Dim query As String = "SELECT * FROM NHANSU"
        Dim table As New DataTable()
        Dim query2 As String = "SELECT * FROM MACV"
        Dim table2 As New DataTable()
        Using conn As New SqlConnection(connectionString)
            Try
                conn.Open()
                Dim adapter As New SqlDataAdapter(query, conn)
                adapter.Fill(table)
                dgvNS.DataSource = table
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message)
            End Try
        End Using
        Using conn As New SqlConnection(connectionString)
            Try
                conn.Open()
                Dim adapter As New SqlDataAdapter(query2, conn)
                adapter.Fill(table2)
                dgvMACV.DataSource = table2
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message)
            End Try
        End Using
    End Sub

    ' Thoát về form chính
    Private Sub btnTHOAT_Click(sender As Object, e As EventArgs) Handles btnTHOAT.Click
        Form1.Show()
        Me.Close()
    End Sub

    ' Khi người dùng click vào DataGridView
    Private Sub dgvNS_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvNS.CellClick
        ' Kiểm tra nếu người dùng đã click vào một dòng hợp lệ
        If e.RowIndex >= 0 Then
            ' Kiểm tra nếu dòng đó có dữ liệu
            If IsDBNull(dgvNS.Rows(e.RowIndex).Cells("MA_NS").Value) OrElse
               String.IsNullOrEmpty(dgvNS.Rows(e.RowIndex).Cells("MA_NS").Value.ToString()) Then
                MessageBox.Show("Không có dữ liệu ở hàng này", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            ' Gán dữ liệu vào các textbox và combobox
            txtMaNS.Text = dgvNS.Rows(e.RowIndex).Cells("MA_NS").Value.ToString()
            txtHoVaTen.Text = dgvNS.Rows(e.RowIndex).Cells("Ho_Va_Ten").Value.ToString()
            cmbGioiTinh.SelectedItem = dgvNS.Rows(e.RowIndex).Cells("Gioi_Tinh").Value.ToString()
            cmbChucVu.SelectedItem = dgvNS.Rows(e.RowIndex).Cells("Chuc_Vu").Value.ToString()

            ' Ngày tháng
            If Not IsDBNull(dgvNS.Rows(e.RowIndex).Cells("Ngay_Sinh").Value) Then
                dtpNgaySinh.Value = Convert.ToDateTime(dgvNS.Rows(e.RowIndex).Cells("Ngay_Sinh").Value)
            End If
            If Not IsDBNull(dgvNS.Rows(e.RowIndex).Cells("Ngay_Vao_Lam").Value) Then
                dtpNgayVaoLam.Value = Convert.ToDateTime(dgvNS.Rows(e.RowIndex).Cells("Ngay_Vao_Lam").Value)
            End If

            ' Doanh thu và lương (nếu có)
            txtDoanhThu.Text = dgvNS.Rows(e.RowIndex).Cells("Doanh_Thu").Value.ToString()
            txtLuong.Text = dgvNS.Rows(e.RowIndex).Cells("Luong").Value.ToString()
        End If
    End Sub

    ' Nút Thêm Nhân Sự
    Private Sub btnTHEM_Click(sender As Object, e As EventArgs) Handles btnTHEM.Click
        ' Kiểm tra đầu vào
        If String.IsNullOrEmpty(txtMaNS.Text) OrElse String.IsNullOrEmpty(txtHoVaTen.Text) OrElse
           String.IsNullOrEmpty(cmbGioiTinh.SelectedItem?.ToString()) Then
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin Mã NS, Họ và Tên, Giới Tính.")
            Return
        End If

        Try
            Dim query As String = "INSERT INTO NHANSU (MA_NS, Ho_Va_Ten, Gioi_Tinh, Ngay_Sinh, Ngay_Vao_Lam) 
                                   VALUES (@MA_NS, @HoVaTen, @GioiTinh, @NgaySinh, @NgayVaoLam)"

            Using conn As New SqlConnection(connectionString)
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@MA_NS", txtMaNS.Text)
                    cmd.Parameters.AddWithValue("@HoVaTen", txtHoVaTen.Text)
                    cmd.Parameters.AddWithValue("@GioiTinh", cmbGioiTinh.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value)
                    cmd.Parameters.AddWithValue("@NgayVaoLam", dtpNgayVaoLam.Value)

                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Nhân sự đã được thêm thành công.")

            ' Reset form và load lại dữ liệu
            txtMaNS.Clear()
            txtHoVaTen.Clear()
            cmbGioiTinh.SelectedIndex = -1
            dtpNgaySinh.Value = DateTime.Now
            dtpNgayVaoLam.Value = DateTime.Now
            LoadNhanSu()

        Catch ex As Exception
            MessageBox.Show("Có lỗi xảy ra: " & ex.Message)
        End Try
    End Sub

    Private Sub btnXOA_Click(sender As Object, e As EventArgs) Handles btnXOA.Click
        ' Kiểm tra nếu chưa chọn mã nhân sự để xóa
        If String.IsNullOrEmpty(txtMaNS.Text) Then
            MessageBox.Show("Vui lòng chọn một nhân sự để xóa.")
            Return
        End If

        ' Xác nhận người dùng có chắc muốn xóa
        Dim confirm As DialogResult = MessageBox.Show("Bạn có chắc muốn xóa nhân sự này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If confirm = DialogResult.No Then
            Return
        End If

        ' Thực hiện xóa
        Try
            Dim connectionString As String = "Server=LAPTOP-O4OBN4QF\SQLEXPRESS;Database=QuanLyBanLKPC;Trusted_Connection=True;TrustServerCertificate=True;"
            Dim query As String = "DELETE FROM NHANSU WHERE MA_NS = @MaNS"

            Using conn As New SqlConnection(connectionString)
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@MaNS", txtMaNS.Text)

                    conn.Open()
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                    If rowsAffected > 0 Then
                        MessageBox.Show("Đã xóa nhân sự thành công.")
                        LoadNhanSu() ' Tải lại danh sách
                        ' Xóa dữ liệu nhập
                        txtMaNS.Clear()
                        txtHoVaTen.Clear()
                        cmbGioiTinh.SelectedIndex = -1
                        cmbChucVu.SelectedIndex = -1
                        dtpNgaySinh.Value = DateTime.Now
                        dtpNgayVaoLam.Value = DateTime.Now
                        txtDoanhThu.Clear()
                        txtLuong.Clear()
                    Else
                        MessageBox.Show("Không tìm thấy nhân sự để xóa.")
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Lỗi khi xóa nhân sự: " & ex.Message)
        End Try
    End Sub

    Private Sub btnSUA_Click(sender As Object, e As EventArgs) Handles btnSUA.Click
        ' Kiểm tra xem đã chọn nhân sự để sửa chưa
        If String.IsNullOrEmpty(txtMaNS.Text) Then
            MessageBox.Show("Vui lòng chọn nhân sự từ danh sách để sửa.")
            Return
        End If

        ' Xác nhận người dùng muốn sửa thông tin nhân sự
        Dim confirm As DialogResult = MessageBox.Show("Bạn có chắc muốn sửa thông tin nhân sự này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If confirm = DialogResult.No Then
            Return
        End If

        Try
            ' Câu lệnh cập nhật thông tin nhân sự
            Dim query As String = "UPDATE NHANSU SET Ho_Va_Ten = @HoVaTen, Gioi_Tinh = @GioiTinh, Ngay_Sinh = @NgaySinh, Ngay_Vao_Lam = @NgayVaoLam WHERE MA_NS = @MA_NS"

            Using conn As New SqlConnection("Server=LAPTOP-O4OBN4QF\SQLEXPRESS;Database=QuanLyBanLKPC;Trusted_Connection=True;TrustServerCertificate=True;")
                Using cmd As New SqlCommand(query, conn)
                    ' Thêm các tham số vào câu lệnh SQL
                    cmd.Parameters.AddWithValue("@MA_NS", txtMaNS.Text)
                    cmd.Parameters.AddWithValue("@HoVaTen", txtHoVaTen.Text)
                    cmd.Parameters.AddWithValue("@GioiTinh", cmbGioiTinh.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value)
                    cmd.Parameters.AddWithValue("@NgayVaoLam", dtpNgayVaoLam.Value)

                    ' Mở kết nối và thực thi câu lệnh SQL
                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' Hiển thị thông báo thành công
            MessageBox.Show("Thông tin nhân sự đã được sửa thành công.")

            ' Cập nhật lại danh sách nhân sự
            LoadNhanSu()

            ' Làm sạch các trường nhập liệu
            txtMaNS.Clear()
            txtHoVaTen.Clear()
            cmbGioiTinh.SelectedIndex = -1
            cmbChucVu.SelectedIndex = -1
            dtpNgaySinh.Value = DateTime.Now
            dtpNgayVaoLam.Value = DateTime.Now
            txtDoanhThu.Clear()
            txtLuong.Clear()

        Catch ex As Exception
            MessageBox.Show("Có lỗi xảy ra: " & ex.Message)
        End Try
    End Sub
    Private Sub tmrGio_Tick(sender As Object, e As EventArgs) Handles tmrGio.Tick
        ' Hiển thị giờ hiện tại trên Label (định dạng giờ, phút, giây)
        lblTime.Text = DateTime.Now.ToString("HH:mm:ss")
    End Sub

    Private Sub cbVisible_CheckedChanged(sender As Object, e As EventArgs) Handles cbVisible.CheckedChanged
        ' Kiểm tra trạng thái của CheckBox
        If cbVisible.Checked Then
            dgvMACV.Visible = True ' Hiển thị DataGridView
        Else
            dgvMACV.Visible = False ' Ẩn DataGridView
        End If
    End Sub
End Class
