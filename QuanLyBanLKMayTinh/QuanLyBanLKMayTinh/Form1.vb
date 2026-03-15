Imports System.Data.SqlClient
Public Class Form1
    Private Function CheckDatabaseConnection() As Boolean
        Dim connectionString As String = "Server=26.130.70.136,1433;Database=QuanLyBanLKPC;User Id=dbuser;Password=123456;TrustServerCertificate=True;"

        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                conn.Close()
            End Using
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not CheckDatabaseConnection() Then
            MessageBox.Show("Không thể kết nối đến Database. Vui lòng kiểm tra VPN hoặc Server!", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Application.Exit()
            Return
        End If

        ' Thiết lập Timer
        tmrGio.Interval = 1000
        tmrGio.Start()
    End Sub
    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btnThoat.Click
        Me.Close()
    End Sub

    Private Sub btnNS_Click(sender As Object, e As EventArgs) Handles btnNS.Click
        NHANSU.Show()
    End Sub

    Private Sub btnKH_Click(sender As Object, e As EventArgs) Handles btnKH.Click
        KHACHHANG.Show()
    End Sub
    Private Sub tmrGio_Tick(sender As Object, e As EventArgs) Handles tmrGio.Tick
        ' Hiển thị giờ hiện tại trên Label (định dạng giờ, phút, giây)
        lblTime.Text = DateTime.Now.ToString("HH:mm:ss")
    End Sub

    Private Sub btnHD_Click(sender As Object, e As EventArgs) Handles btnHD.Click
        HOADON.Show()
    End Sub

    Private Sub btnLK_Click(sender As Object, e As EventArgs) Handles btnLK.Click
        KHOLK.Show()
    End Sub


End Class
