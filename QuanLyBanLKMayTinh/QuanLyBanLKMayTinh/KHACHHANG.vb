Imports System.Data
Imports System.Globalization
Imports System.Net
Imports System.Threading
Imports Microsoft.Data.SqlClient

Public Class KHACHHANG
    ' Chuỗi kết nối đến SQL Server Express
    Private connectionString As String = "Server=LAPTOP-O4OBN4QF\SQLEXPRESS;Database=QuanLyBanLKPC;Trusted_Connection=True;TrustServerCertificate=True;"

    Private Sub KHACHHANG_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadKhachHang()
        ' Thiết lập Interval cho Timer là 1000ms (1 giây)
        tmrGio.Interval = 10

        Using conn As New SqlConnection(connectionString)
            Dim cmd As New SqlCommand("SELECT * FROM KHACHHANG", conn)
            Dim adapter As New SqlDataAdapter(cmd)
            Dim table As New DataTable()
            adapter.Fill(table)
            dgvKH.DataSource = table
        End Using
        ' Bắt đầu Timer
        tmrGio.Start()
    End Sub
    Private Sub tmrGio_Tick(sender As Object, e As EventArgs) Handles tmrGio.Tick
        ' Hiển thị giờ hiện tại trên Label (định dạng giờ, phút, giây)
        lblTime.Text = DateTime.Now.ToString("HH:mm:ss")
    End Sub

    Private Sub LoadKhachHang()
        Dim query As String = "SELECT * FROM KHACHHANG"
        Dim query2 As String = "SELECT * FROM XHCT"
        Dim table As New DataTable()
        Dim table2 As New DataTable()
        Using conn As New SqlConnection(connectionString)
            Try
                conn.Open()
                Dim adapter As New SqlDataAdapter(query, conn)
                adapter.Fill(table)
                dgvKH.DataSource = table
                Dim adapter2 As New SqlDataAdapter(query2, conn)
                adapter2.Fill(table2)
                dgvXHCT.DataSource = table2
            Catch ex As Exception
                MessageBox.Show("Lỗi khi tải dữ liệu: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub btnTHOAT_Click(sender As Object, e As EventArgs) Handles btnTHOAT.Click
        Close
    End Sub

    Private Sub cbVisibleXHCT_CheckedChanged(sender As Object, e As EventArgs) Handles cbVisibleXHCT.CheckedChanged
        ' Kiểm tra trạng thái của CheckBox
        If cbVisibleXHCT.Checked Then
            dgvXHCT.Visible = True ' Hiển thị DataGridView
        Else
            dgvXHCT.Visible = False ' Ẩn DataGridView
        End If
    End Sub

    Private Sub dgvKH_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKH.CellClick
        ' Kiểm tra chỉ số dòng được click có hợp lệ (không phải dòng header hay dòng mới)
        If e.RowIndex >= 0 AndAlso e.RowIndex < dgvKH.Rows.Count - 1 Then
            Dim row As DataGridViewRow = dgvKH.Rows(e.RowIndex)

            ' Kiểm tra MA_KH có dữ liệu không
            If IsDBNull(row.Cells("MA_KH").Value) OrElse String.IsNullOrWhiteSpace(row.Cells("MA_KH").Value.ToString()) Then
                MessageBox.Show("Không có dữ liệu ở hàng này", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            ' Gán dữ liệu vào các TextBox
            txtMaKH.Text = If(IsDBNull(row.Cells("MA_KH").Value), "", row.Cells("MA_KH").Value.ToString())
            txtHoVaTen.Text = If(IsDBNull(row.Cells("Ho_Va_Ten_KH").Value), "", row.Cells("Ho_Va_Ten_KH").Value.ToString())
            txtSDT.Text = If(IsDBNull(row.Cells("SDT").Value), "", row.Cells("SDT").Value.ToString())
            txtSTCT.Text = If(IsDBNull(row.Cells("So_Tien_Chi_Tieu").Value), "", row.Cells("So_Tien_Chi_Tieu").Value.ToString())
            txtDiaChi.Text = If(IsDBNull(row.Cells("Dia_Chi").Value), "", row.Cells("Dia_Chi").Value.ToString())

            ' Gán dữ liệu vào ComboBox - kiểm tra giá trị có tồn tại trước khi gán
            Dim gioiTinh As String = If(IsDBNull(row.Cells("Gioi_Tinh").Value), "", row.Cells("Gioi_Tinh").Value.ToString())
            If cmbGioiTinh.Items.Contains(gioiTinh) Then
                cmbGioiTinh.SelectedItem = gioiTinh
            Else
                cmbGioiTinh.SelectedIndex = -1
            End If

            Dim maCT As String = If(IsDBNull(row.Cells("MA_CT").Value), "", row.Cells("MA_CT").Value.ToString())
            If cmbMACT.Items.Contains(maCT) Then
                cmbMACT.SelectedItem = maCT
            Else
                cmbMACT.SelectedIndex = -1
            End If

            ' Gán ngày sinh nếu có
            If Not IsDBNull(row.Cells("Ngay_Sinh").Value) Then
                Dim ngaySinh As Date
                If Date.TryParse(row.Cells("Ngay_Sinh").Value.ToString(), ngaySinh) Then
                    dtpNgaySinh.Value = ngaySinh
                End If
            End If
        End If
    End Sub
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Dim query As String = "INSERT INTO KHACHHANG (MA_KH, Ho_Va_Ten_KH, Gioi_Tinh, MA_CT, SDT, So_Tien_Chi_Tieu, Ngay_Sinh, Dia_Chi) " &
                              "VALUES (@MA_KH, @Ten, @GT, @MA_CT, @SDT, @STCT, @NS, @DiaChi)"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@MA_KH", txtMaKH.Text)
            cmd.Parameters.AddWithValue("@Ten", txtHoVaTen.Text)
            cmd.Parameters.AddWithValue("@GT", cmbGioiTinh.Text)
            cmd.Parameters.AddWithValue("@MA_CT", cmbMACT.Text)
            cmd.Parameters.AddWithValue("@SDT", txtSDT.Text)
            cmd.Parameters.AddWithValue("@STCT", txtSTCT.Text)
            cmd.Parameters.AddWithValue("@NS", dtpNgaySinh.Value)
            cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text) ' Thêm dòng này
            cmd.ExecuteNonQuery()
        End Using
        LoadKhachHang()
    End Sub
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Dim query As String = "UPDATE KHACHHANG SET Ho_Va_Ten_KH = @Ten, Gioi_Tinh = @GT, MA_CT = @MA_CT, SDT = @SDT, So_Tien_Chi_Tieu = @STCT, Ngay_Sinh = @NS, Dia_Chi = @DiaChi " &
                              "WHERE MA_KH = @MA_KH"
            Dim cmd As New SqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@MA_KH", txtMaKH.Text)
            cmd.Parameters.AddWithValue("@Ten", txtHoVaTen.Text)
            cmd.Parameters.AddWithValue("@GT", cmbGioiTinh.Text)
            cmd.Parameters.AddWithValue("@MA_CT", cmbMACT.Text)
            cmd.Parameters.AddWithValue("@SDT", txtSDT.Text)
            cmd.Parameters.AddWithValue("@STCT", txtSTCT.Text)
            cmd.Parameters.AddWithValue("@NS", dtpNgaySinh.Value)
            cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text) ' Thêm dòng này
            cmd.ExecuteNonQuery()
        End Using
        LoadKhachHang()
    End Sub
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        Dim result = MessageBox.Show("Bạn có chắc chắn muốn xoá khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo)
        If result = DialogResult.Yes Then
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "DELETE FROM KHACHHANG WHERE MA_KH = @MA_KH"
                Dim cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@MA_KH", txtMaKH.Text)
                cmd.ExecuteNonQuery()
            End Using
            LoadKhachHang()
        End If
    End Sub


End Class