<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HOADON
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(HOADON))
        Me.btnTHOAT = New System.Windows.Forms.Button()
        Me.dgvHOADON = New System.Windows.Forms.DataGridView()
        Me.dgvCTHD = New System.Windows.Forms.DataGridView()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SqlCommand1 = New Microsoft.Data.SqlClient.SqlCommand()
        Me.txtMAHD = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtMAKH = New System.Windows.Forms.TextBox()
        Me.txtMANV = New System.Windows.Forms.TextBox()
        Me.dtpNgayXuatHD = New System.Windows.Forms.DateTimePicker()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtMALK = New System.Windows.Forms.TextBox()
        Me.txtSDT = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtDiaChi = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtHoVaTen = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtTenLK = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtHangSX = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtSL = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtGiaLK = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtUuDai = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtDonGia = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtTong = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.btnXuat = New System.Windows.Forms.Button()
        Me.ppdXuatHD = New System.Windows.Forms.PrintPreviewDialog()
        CType(Me.dgvHOADON, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvCTHD, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnTHOAT
        '
        Me.btnTHOAT.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTHOAT.Location = New System.Drawing.Point(897, 187)
        Me.btnTHOAT.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnTHOAT.Name = "btnTHOAT"
        Me.btnTHOAT.Size = New System.Drawing.Size(221, 40)
        Me.btnTHOAT.TabIndex = 27
        Me.btnTHOAT.Text = "VỀ MENU"
        Me.btnTHOAT.UseVisualStyleBackColor = True
        '
        'dgvHOADON
        '
        Me.dgvHOADON.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvHOADON.Location = New System.Drawing.Point(10, 274)
        Me.dgvHOADON.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvHOADON.Name = "dgvHOADON"
        Me.dgvHOADON.RowHeadersWidth = 51
        Me.dgvHOADON.Size = New System.Drawing.Size(1126, 93)
        Me.dgvHOADON.TabIndex = 28
        '
        'dgvCTHD
        '
        Me.dgvCTHD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvCTHD.Location = New System.Drawing.Point(10, 401)
        Me.dgvCTHD.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvCTHD.Name = "dgvCTHD"
        Me.dgvCTHD.RowHeadersWidth = 51
        Me.dgvCTHD.Size = New System.Drawing.Size(1126, 70)
        Me.dgvCTHD.TabIndex = 29
        '
        'btnXoa
        '
        Me.btnXoa.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnXoa.Location = New System.Drawing.Point(897, 99)
        Me.btnXoa.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(221, 40)
        Me.btnXoa.TabIndex = 48
        Me.btnXoa.Text = "XOÁ"
        Me.btnXoa.UseVisualStyleBackColor = True
        '
        'btnSua
        '
        Me.btnSua.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSua.Location = New System.Drawing.Point(897, 54)
        Me.btnSua.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(221, 41)
        Me.btnSua.TabIndex = 47
        Me.btnSua.Text = "SỬA"
        Me.btnSua.UseVisualStyleBackColor = True
        '
        'btnThem
        '
        Me.btnThem.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnThem.Location = New System.Drawing.Point(897, 10)
        Me.btnThem.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(221, 40)
        Me.btnThem.TabIndex = 46
        Me.btnThem.Text = "THÊM"
        Me.btnThem.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(641, 7)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(82, 28)
        Me.Label1.TabIndex = 49
        Me.Label1.Text = "Mã NV:"
        '
        'SqlCommand1
        '
        Me.SqlCommand1.CommandTimeout = 30
        Me.SqlCommand1.EnableOptimizedParameterBinding = False
        '
        'txtMAHD
        '
        Me.txtMAHD.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMAHD.Location = New System.Drawing.Point(99, 9)
        Me.txtMAHD.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtMAHD.Name = "txtMAHD"
        Me.txtMAHD.Size = New System.Drawing.Size(74, 30)
        Me.txtMAHD.TabIndex = 52
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(12, 7)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(83, 28)
        Me.Label2.TabIndex = 51
        Me.Label2.Text = "Mã HD:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(12, 50)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(81, 28)
        Me.Label3.TabIndex = 53
        Me.Label3.Text = "Mã KH:"
        '
        'txtMAKH
        '
        Me.txtMAKH.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMAKH.Location = New System.Drawing.Point(99, 53)
        Me.txtMAKH.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtMAKH.Name = "txtMAKH"
        Me.txtMAKH.Size = New System.Drawing.Size(74, 30)
        Me.txtMAKH.TabIndex = 54
        '
        'txtMANV
        '
        Me.txtMANV.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMANV.Location = New System.Drawing.Point(729, 9)
        Me.txtMANV.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtMANV.Name = "txtMANV"
        Me.txtMANV.Size = New System.Drawing.Size(74, 30)
        Me.txtMANV.TabIndex = 55
        '
        'dtpNgayXuatHD
        '
        Me.dtpNgayXuatHD.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold)
        Me.dtpNgayXuatHD.Location = New System.Drawing.Point(385, 9)
        Me.dtpNgayXuatHD.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dtpNgayXuatHD.Name = "dtpNgayXuatHD"
        Me.dtpNgayXuatHD.Size = New System.Drawing.Size(250, 30)
        Me.dtpNgayXuatHD.TabIndex = 57
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(179, 7)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(200, 28)
        Me.Label4.TabIndex = 56
        Me.Label4.Text = "Ngày xuất hoá đơn:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(12, 86)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(76, 28)
        Me.Label5.TabIndex = 58
        Me.Label5.Text = "Mã LK:"
        '
        'txtMALK
        '
        Me.txtMALK.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMALK.Location = New System.Drawing.Point(99, 88)
        Me.txtMALK.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtMALK.Name = "txtMALK"
        Me.txtMALK.Size = New System.Drawing.Size(74, 30)
        Me.txtMALK.TabIndex = 59
        '
        'txtSDT
        '
        Me.txtSDT.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSDT.Location = New System.Drawing.Point(682, 53)
        Me.txtSDT.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtSDT.Name = "txtSDT"
        Me.txtSDT.Size = New System.Drawing.Size(121, 30)
        Me.txtSDT.TabIndex = 65
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(621, 51)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(55, 28)
        Me.Label8.TabIndex = 64
        Me.Label8.Text = "SĐT:"
        '
        'txtDiaChi
        '
        Me.txtDiaChi.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDiaChi.Location = New System.Drawing.Point(110, 168)
        Me.txtDiaChi.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtDiaChi.Name = "txtDiaChi"
        Me.txtDiaChi.Size = New System.Drawing.Size(522, 30)
        Me.txtDiaChi.TabIndex = 63
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(12, 173)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(83, 28)
        Me.Label6.TabIndex = 62
        Me.Label6.Text = "Địa chỉ:"
        '
        'txtHoVaTen
        '
        Me.txtHoVaTen.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtHoVaTen.Location = New System.Drawing.Point(408, 51)
        Me.txtHoVaTen.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtHoVaTen.Name = "txtHoVaTen"
        Me.txtHoVaTen.Size = New System.Drawing.Size(213, 30)
        Me.txtHoVaTen.TabIndex = 61
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(179, 51)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(224, 28)
        Me.Label7.TabIndex = 60
        Me.Label7.Text = "Họ và tên khách hàng:"
        '
        'txtTenLK
        '
        Me.txtTenLK.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTenLK.Location = New System.Drawing.Point(323, 88)
        Me.txtTenLK.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtTenLK.Name = "txtTenLK"
        Me.txtTenLK.Size = New System.Drawing.Size(353, 30)
        Me.txtTenLK.TabIndex = 67
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(179, 86)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(138, 28)
        Me.Label9.TabIndex = 66
        Me.Label9.Text = "Tên linh kiện:"
        '
        'txtHangSX
        '
        Me.txtHangSX.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtHangSX.Location = New System.Drawing.Point(628, 128)
        Me.txtHangSX.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtHangSX.Name = "txtHangSX"
        Me.txtHangSX.Size = New System.Drawing.Size(107, 30)
        Me.txtHangSX.TabIndex = 69
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(468, 138)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(153, 28)
        Me.Label10.TabIndex = 68
        Me.Label10.Text = "Hãng sản xuất:"
        '
        'txtSL
        '
        Me.txtSL.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSL.Location = New System.Drawing.Point(424, 128)
        Me.txtSL.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtSL.Name = "txtSL"
        Me.txtSL.Size = New System.Drawing.Size(39, 30)
        Me.txtSL.TabIndex = 71
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(315, 138)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(102, 28)
        Me.Label11.TabIndex = 70
        Me.Label11.Text = "Số lượng:"
        '
        'txtGiaLK
        '
        Me.txtGiaLK.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGiaLK.Location = New System.Drawing.Point(154, 128)
        Me.txtGiaLK.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtGiaLK.Name = "txtGiaLK"
        Me.txtGiaLK.Size = New System.Drawing.Size(156, 30)
        Me.txtGiaLK.TabIndex = 73
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(12, 138)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(136, 28)
        Me.Label12.TabIndex = 72
        Me.Label12.Text = "Giá linh kiện:"
        '
        'txtUuDai
        '
        Me.txtUuDai.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUuDai.Location = New System.Drawing.Point(443, 202)
        Me.txtUuDai.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtUuDai.Name = "txtUuDai"
        Me.txtUuDai.Size = New System.Drawing.Size(44, 30)
        Me.txtUuDai.TabIndex = 75
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(249, 204)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(188, 28)
        Me.Label13.TabIndex = 74
        Me.Label13.Text = "Ưu đãi thành viên:"
        '
        'txtDonGia
        '
        Me.txtDonGia.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDonGia.Location = New System.Drawing.Point(110, 202)
        Me.txtDonGia.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtDonGia.Name = "txtDonGia"
        Me.txtDonGia.Size = New System.Drawing.Size(133, 30)
        Me.txtDonGia.TabIndex = 77
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(12, 204)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(92, 28)
        Me.Label14.TabIndex = 76
        Me.Label14.Text = "Đơn giá:"
        '
        'txtTong
        '
        Me.txtTong.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTong.Location = New System.Drawing.Point(662, 202)
        Me.txtTong.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtTong.Name = "txtTong"
        Me.txtTong.Size = New System.Drawing.Size(141, 30)
        Me.txtTong.TabIndex = 79
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(493, 204)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(163, 28)
        Me.Label15.TabIndex = 78
        Me.Label15.Text = "Số tiền phải trả:"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(12, 244)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(150, 28)
        Me.Label16.TabIndex = 80
        Me.Label16.Text = "Bảng hoá đơn:"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(8, 369)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(223, 28)
        Me.Label17.TabIndex = 81
        Me.Label17.Text = "Bảng chi tiết hoá đơn:"
        '
        'btnXuat
        '
        Me.btnXuat.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnXuat.Location = New System.Drawing.Point(897, 143)
        Me.btnXuat.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnXuat.Name = "btnXuat"
        Me.btnXuat.Size = New System.Drawing.Size(221, 40)
        Me.btnXuat.TabIndex = 82
        Me.btnXuat.Text = "XUẤT HOÁ ĐƠN"
        Me.btnXuat.UseVisualStyleBackColor = True
        '
        'ppdXuatHD
        '
        Me.ppdXuatHD.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.ppdXuatHD.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.ppdXuatHD.ClientSize = New System.Drawing.Size(400, 300)
        Me.ppdXuatHD.Enabled = True
        Me.ppdXuatHD.Icon = CType(resources.GetObject("ppdXuatHD.Icon"), System.Drawing.Icon)
        Me.ppdXuatHD.Name = "ppdXuatHD"
        Me.ppdXuatHD.Visible = False
        '
        'HOADON
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1150, 478)
        Me.Controls.Add(Me.btnXuat)
        Me.Controls.Add(Me.Label17)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.txtTong)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.txtDonGia)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.txtUuDai)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.txtGiaLK)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.txtSL)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.txtHangSX)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.txtTenLK)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.txtSDT)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txtDiaChi)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txtHoVaTen)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txtMALK)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.dtpNgayXuatHD)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtMANV)
        Me.Controls.Add(Me.txtMAKH)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtMAHD)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnXoa)
        Me.Controls.Add(Me.btnSua)
        Me.Controls.Add(Me.btnThem)
        Me.Controls.Add(Me.dgvCTHD)
        Me.Controls.Add(Me.dgvHOADON)
        Me.Controls.Add(Me.btnTHOAT)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "HOADON"
        Me.Text = "Quản lý hoá đơn"
        CType(Me.dgvHOADON, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvCTHD, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnTHOAT As Button
    Friend WithEvents dgvHOADON As DataGridView
    Friend WithEvents dgvCTHD As DataGridView
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnThem As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents SqlCommand1 As Microsoft.Data.SqlClient.SqlCommand
    Friend WithEvents txtMAHD As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtMAKH As TextBox
    Friend WithEvents txtMANV As TextBox
    Friend WithEvents dtpNgayXuatHD As DateTimePicker
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Public WithEvents txtMALK As TextBox
    Friend WithEvents txtSDT As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtDiaChi As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtHoVaTen As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtTenLK As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtHangSX As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtSL As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents txtGiaLK As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents txtUuDai As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents txtDonGia As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents txtTong As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents btnXuat As Button
    Friend WithEvents ppdXuatHD As PrintPreviewDialog
End Class
