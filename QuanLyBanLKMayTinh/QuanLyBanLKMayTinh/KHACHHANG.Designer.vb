<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class KHACHHANG
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.dgvKH = New System.Windows.Forms.DataGridView()
        Me.tmrGio = New System.Windows.Forms.Timer(Me.components)
        Me.lblTime = New System.Windows.Forms.Label()
        Me.btnTHOAT = New System.Windows.Forms.Button()
        Me.cbVisibleXHCT = New System.Windows.Forms.CheckBox()
        Me.cmbMACT = New System.Windows.Forms.ComboBox()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.txtSTCT = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.dtpNgaySinh = New System.Windows.Forms.DateTimePicker()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.cmbGioiTinh = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtHoVaTen = New System.Windows.Forms.TextBox()
        Me.txtMaKH = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dgvXHCT = New System.Windows.Forms.DataGridView()
        Me.txtDiaChi = New System.Windows.Forms.TextBox()
        Me.txtSDT = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        CType(Me.dgvKH, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvXHCT, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvKH
        '
        Me.dgvKH.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvKH.Location = New System.Drawing.Point(12, 192)
        Me.dgvKH.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvKH.Name = "dgvKH"
        Me.dgvKH.RowHeadersWidth = 51
        Me.dgvKH.Size = New System.Drawing.Size(1091, 161)
        Me.dgvKH.TabIndex = 1
        '
        'tmrGio
        '
        '
        'lblTime
        '
        Me.lblTime.AutoSize = True
        Me.lblTime.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTime.Location = New System.Drawing.Point(12, 355)
        Me.lblTime.Name = "lblTime"
        Me.lblTime.Size = New System.Drawing.Size(43, 23)
        Me.lblTime.TabIndex = 25
        Me.lblTime.Text = "-- --"
        '
        'btnTHOAT
        '
        Me.btnTHOAT.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTHOAT.Location = New System.Drawing.Point(637, 140)
        Me.btnTHOAT.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnTHOAT.Name = "btnTHOAT"
        Me.btnTHOAT.Size = New System.Drawing.Size(125, 35)
        Me.btnTHOAT.TabIndex = 26
        Me.btnTHOAT.Text = "VỀ MENU"
        Me.btnTHOAT.UseVisualStyleBackColor = True
        '
        'cbVisibleXHCT
        '
        Me.cbVisibleXHCT.AutoSize = True
        Me.cbVisibleXHCT.Location = New System.Drawing.Point(503, 16)
        Me.cbVisibleXHCT.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cbVisibleXHCT.Name = "cbVisibleXHCT"
        Me.cbVisibleXHCT.Size = New System.Drawing.Size(116, 20)
        Me.cbVisibleXHCT.TabIndex = 47
        Me.cbVisibleXHCT.Text = "Ẩn/Hiện XHCT"
        Me.cbVisibleXHCT.UseVisualStyleBackColor = True
        '
        'cmbMACT
        '
        Me.cmbMACT.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbMACT.FormattingEnabled = True
        Me.cmbMACT.Items.AddRange(New Object() {"EL", "PRE", "MEM", "POT", "NEW"})
        Me.cmbMACT.Location = New System.Drawing.Point(385, 9)
        Me.cmbMACT.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbMACT.Name = "cmbMACT"
        Me.cmbMACT.Size = New System.Drawing.Size(111, 31)
        Me.cmbMACT.TabIndex = 46
        '
        'btnXoa
        '
        Me.btnXoa.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnXoa.Location = New System.Drawing.Point(637, 53)
        Me.btnXoa.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(125, 43)
        Me.btnXoa.TabIndex = 44
        Me.btnXoa.Text = "XOÁ"
        Me.btnXoa.UseVisualStyleBackColor = True
        '
        'btnSua
        '
        Me.btnSua.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSua.Location = New System.Drawing.Point(637, 100)
        Me.btnSua.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(125, 36)
        Me.btnSua.TabIndex = 43
        Me.btnSua.Text = "SỬA"
        Me.btnSua.UseVisualStyleBackColor = True
        '
        'btnThem
        '
        Me.btnThem.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnThem.Location = New System.Drawing.Point(637, 10)
        Me.btnThem.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(125, 39)
        Me.btnThem.TabIndex = 42
        Me.btnThem.Text = "THÊM"
        Me.btnThem.UseVisualStyleBackColor = True
        '
        'txtSTCT
        '
        Me.txtSTCT.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSTCT.Location = New System.Drawing.Point(401, 74)
        Me.txtSTCT.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtSTCT.Name = "txtSTCT"
        Me.txtSTCT.Size = New System.Drawing.Size(166, 30)
        Me.txtSTCT.TabIndex = 39
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(235, 74)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(160, 28)
        Me.Label7.TabIndex = 38
        Me.Label7.Text = "Số tiền chi tiêu:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(255, 9)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(124, 28)
        Me.Label6.TabIndex = 37
        Me.Label6.Text = "Mã chi tiêu:"
        '
        'dtpNgaySinh
        '
        Me.dtpNgaySinh.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold)
        Me.dtpNgaySinh.Location = New System.Drawing.Point(129, 112)
        Me.dtpNgaySinh.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dtpNgaySinh.Name = "dtpNgaySinh"
        Me.dtpNgaySinh.Size = New System.Drawing.Size(250, 30)
        Me.dtpNgaySinh.TabIndex = 35
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(11, 148)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(83, 28)
        Me.Label5.TabIndex = 34
        Me.Label5.Text = "Địa chỉ:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(11, 112)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(112, 28)
        Me.Label4.TabIndex = 33
        Me.Label4.Text = "Ngày sinh:"
        '
        'cmbGioiTinh
        '
        Me.cmbGioiTinh.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbGioiTinh.FormattingEnabled = True
        Me.cmbGioiTinh.Items.AddRange(New Object() {"Nam", "Nu"})
        Me.cmbGioiTinh.Location = New System.Drawing.Point(118, 74)
        Me.cmbGioiTinh.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbGioiTinh.Name = "cmbGioiTinh"
        Me.cmbGioiTinh.Size = New System.Drawing.Size(111, 31)
        Me.cmbGioiTinh.TabIndex = 32
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(12, 72)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(100, 28)
        Me.Label3.TabIndex = 31
        Me.Label3.Text = "Giới tính:"
        '
        'txtHoVaTen
        '
        Me.txtHoVaTen.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtHoVaTen.Location = New System.Drawing.Point(235, 42)
        Me.txtHoVaTen.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtHoVaTen.Name = "txtHoVaTen"
        Me.txtHoVaTen.Size = New System.Drawing.Size(213, 30)
        Me.txtHoVaTen.TabIndex = 30
        '
        'txtMaKH
        '
        Me.txtMaKH.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMaKH.Location = New System.Drawing.Point(97, 9)
        Me.txtMaKH.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtMaKH.Name = "txtMaKH"
        Me.txtMaKH.Size = New System.Drawing.Size(153, 30)
        Me.txtMaKH.TabIndex = 29
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(12, 41)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(224, 28)
        Me.Label2.TabIndex = 28
        Me.Label2.Text = "Họ và tên khách hàng:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(11, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(81, 28)
        Me.Label1.TabIndex = 27
        Me.Label1.Text = "Mã KH:"
        '
        'dgvXHCT
        '
        Me.dgvXHCT.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvXHCT.Location = New System.Drawing.Point(768, 9)
        Me.dgvXHCT.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvXHCT.Name = "dgvXHCT"
        Me.dgvXHCT.RowHeadersWidth = 51
        Me.dgvXHCT.Size = New System.Drawing.Size(335, 166)
        Me.dgvXHCT.TabIndex = 48
        Me.dgvXHCT.Visible = False
        '
        'txtDiaChi
        '
        Me.txtDiaChi.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiaChi.Location = New System.Drawing.Point(97, 149)
        Me.txtDiaChi.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtDiaChi.Name = "txtDiaChi"
        Me.txtDiaChi.Size = New System.Drawing.Size(533, 30)
        Me.txtDiaChi.TabIndex = 49
        '
        'txtSDT
        '
        Me.txtSDT.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSDT.Location = New System.Drawing.Point(446, 110)
        Me.txtSDT.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtSDT.Name = "txtSDT"
        Me.txtSDT.Size = New System.Drawing.Size(184, 30)
        Me.txtSDT.TabIndex = 51
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(385, 112)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(55, 28)
        Me.Label8.TabIndex = 50
        Me.Label8.Text = "SĐT:"
        '
        'KHACHHANG
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1115, 381)
        Me.Controls.Add(Me.txtSDT)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txtDiaChi)
        Me.Controls.Add(Me.dgvXHCT)
        Me.Controls.Add(Me.cbVisibleXHCT)
        Me.Controls.Add(Me.cmbMACT)
        Me.Controls.Add(Me.btnXoa)
        Me.Controls.Add(Me.btnSua)
        Me.Controls.Add(Me.btnThem)
        Me.Controls.Add(Me.txtSTCT)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.dtpNgaySinh)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.cmbGioiTinh)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtHoVaTen)
        Me.Controls.Add(Me.txtMaKH)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnTHOAT)
        Me.Controls.Add(Me.lblTime)
        Me.Controls.Add(Me.dgvKH)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "KHACHHANG"
        Me.Text = "Quản lý khách hàng"
        CType(Me.dgvKH, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvXHCT, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvKH As DataGridView
    Friend WithEvents tmrGio As Timer
    Friend WithEvents lblTime As Label
    Friend WithEvents btnTHOAT As Button
    Friend WithEvents cbVisibleXHCT As CheckBox
    Friend WithEvents cmbMACT As ComboBox
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnThem As Button
    Friend WithEvents txtSTCT As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents dtpNgaySinh As DateTimePicker
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents cmbGioiTinh As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtHoVaTen As TextBox
    Friend WithEvents txtMaKH As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvXHCT As DataGridView
    Friend WithEvents txtDiaChi As TextBox
    Friend WithEvents txtSDT As TextBox
    Friend WithEvents Label8 As Label
End Class
