Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Thiết lập Interval cho Timer là 1000ms (1 giây)
        tmrGio.Interval = 10

        ' Bắt đầu Timer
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
