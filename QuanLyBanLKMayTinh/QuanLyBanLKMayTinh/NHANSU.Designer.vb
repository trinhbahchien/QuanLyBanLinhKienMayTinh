<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class NHANSU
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
        Me.dgvNS = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtMaNS = New System.Windows.Forms.TextBox()
        Me.txtHoVaTen = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cmbGioiTinh = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.dtpNgaySinh = New System.Windows.Forms.DateTimePicker()
        Me.dtpNgayVaoLam = New System.Windows.Forms.DateTimePicker()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtDoanhThu = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtLuong = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.btnTHEM = New System.Windows.Forms.Button()
        Me.btnSUA = New System.Windows.Forms.Button()
        Me.btnXOA = New System.Windows.Forms.Button()
        Me.btnTHOAT = New System.Windows.Forms.Button()
        Me.cmbChucVu = New System.Windows.Forms.ComboBox()
        Me.dgvMACV = New System.Windows.Forms.DataGridView()
        Me.lblTime = New System.Windows.Forms.Label()
        Me.tmrGio = New System.Windows.Forms.Timer(Me.components)
        Me.cbVisible = New System.Windows.Forms.CheckBox()
        CType(Me.dgvNS, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvMACV, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvNS
        '
        Me.dgvNS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvNS.Location = New System.Drawing.Point(12, 197)
        Me.dgvNS.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvNS.Name = "dgvNS"
        Me.dgvNS.RowHeadersWidth = 51
        Me.dgvNS.Size = New System.Drawing.Size(1040, 142)
        Me.dgvNS.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 7)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(80, 28)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Mã NS:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(12, 44)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(109, 28)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Họ và tên:"
        '
        'txtMaNS
        '
        Me.txtMaNS.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMaNS.Location = New System.Drawing.Point(98, 7)
        Me.txtMaNS.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtMaNS.Name = "txtMaNS"
        Me.txtMaNS.Size = New System.Drawing.Size(153, 30)
        Me.txtMaNS.TabIndex = 3
        '
        'txtHoVaTen
        '
        Me.txtHoVaTen.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtHoVaTen.Location = New System.Drawing.Point(127, 46)
        Me.txtHoVaTen.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtHoVaTen.Name = "txtHoVaTen"
        Me.txtHoVaTen.Size = New System.Drawing.Size(213, 30)
        Me.txtHoVaTen.TabIndex = 4
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(12, 78)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(100, 28)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Giới tính:"
        '
        'cmbGioiTinh
        '
        Me.cmbGioiTinh.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbGioiTinh.FormattingEnabled = True
        Me.cmbGioiTinh.Items.AddRange(New Object() {"Nam", "Nu"})
        Me.cmbGioiTinh.Location = New System.Drawing.Point(118, 80)
        Me.cmbGioiTinh.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbGioiTinh.Name = "cmbGioiTinh"
        Me.cmbGioiTinh.Size = New System.Drawing.Size(111, 31)
        Me.cmbGioiTinh.TabIndex = 6
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(12, 116)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(112, 28)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Ngày sinh:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(12, 149)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(148, 28)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Ngày vào làm:"
        '
        'dtpNgaySinh
        '
        Me.dtpNgaySinh.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold)
        Me.dtpNgaySinh.Location = New System.Drawing.Point(130, 116)
        Me.dtpNgaySinh.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dtpNgaySinh.Name = "dtpNgaySinh"
        Me.dtpNgaySinh.Size = New System.Drawing.Size(250, 30)
        Me.dtpNgaySinh.TabIndex = 9
        '
        'dtpNgayVaoLam
        '
        Me.dtpNgayVaoLam.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold)
        Me.dtpNgayVaoLam.Location = New System.Drawing.Point(166, 150)
        Me.dtpNgayVaoLam.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dtpNgayVaoLam.Name = "dtpNgayVaoLam"
        Me.dtpNgayVaoLam.Size = New System.Drawing.Size(250, 30)
        Me.dtpNgayVaoLam.TabIndex = 10
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(257, 7)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(93, 28)
        Me.Label6.TabIndex = 11
        Me.Label6.Text = "Chức vụ:"
        '
        'txtDoanhThu
        '
        Me.txtDoanhThu.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDoanhThu.Location = New System.Drawing.Point(356, 80)
        Me.txtDoanhThu.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtDoanhThu.Name = "txtDoanhThu"
        Me.txtDoanhThu.Size = New System.Drawing.Size(166, 30)
        Me.txtDoanhThu.TabIndex = 14
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(235, 80)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(117, 28)
        Me.Label7.TabIndex = 13
        Me.Label7.Text = "Doanh thu:"
        '
        'txtLuong
        '
        Me.txtLuong.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLuong.Location = New System.Drawing.Point(439, 46)
        Me.txtLuong.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtLuong.Name = "txtLuong"
        Me.txtLuong.Size = New System.Drawing.Size(166, 30)
        Me.txtLuong.TabIndex = 16
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(356, 44)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(77, 28)
        Me.Label8.TabIndex = 15
        Me.Label8.Text = "Lương:"
        '
        'btnTHEM
        '
        Me.btnTHEM.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTHEM.Location = New System.Drawing.Point(624, 10)
        Me.btnTHEM.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnTHEM.Name = "btnTHEM"
        Me.btnTHEM.Size = New System.Drawing.Size(125, 41)
        Me.btnTHEM.TabIndex = 17
        Me.btnTHEM.Text = "THÊM"
        Me.btnTHEM.UseVisualStyleBackColor = True
        '
        'btnSUA
        '
        Me.btnSUA.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSUA.Location = New System.Drawing.Point(624, 102)
        Me.btnSUA.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnSUA.Name = "btnSUA"
        Me.btnSUA.Size = New System.Drawing.Size(125, 42)
        Me.btnSUA.TabIndex = 18
        Me.btnSUA.Text = "SỬA"
        Me.btnSUA.UseVisualStyleBackColor = True
        '
        'btnXOA
        '
        Me.btnXOA.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnXOA.Location = New System.Drawing.Point(624, 55)
        Me.btnXOA.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnXOA.Name = "btnXOA"
        Me.btnXOA.Size = New System.Drawing.Size(125, 43)
        Me.btnXOA.TabIndex = 19
        Me.btnXOA.Text = "XOÁ"
        Me.btnXOA.UseVisualStyleBackColor = True
        '
        'btnTHOAT
        '
        Me.btnTHOAT.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTHOAT.Location = New System.Drawing.Point(624, 150)
        Me.btnTHOAT.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnTHOAT.Name = "btnTHOAT"
        Me.btnTHOAT.Size = New System.Drawing.Size(125, 43)
        Me.btnTHOAT.TabIndex = 20
        Me.btnTHOAT.Text = "VỀ MENU"
        Me.btnTHOAT.UseVisualStyleBackColor = True
        '
        'cmbChucVu
        '
        Me.cmbChucVu.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbChucVu.FormattingEnabled = True
        Me.cmbChucVu.Items.AddRange(New Object() {"GD", "PD", "QL", "NV"})
        Me.cmbChucVu.Location = New System.Drawing.Point(356, 7)
        Me.cmbChucVu.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbChucVu.Name = "cmbChucVu"
        Me.cmbChucVu.Size = New System.Drawing.Size(111, 31)
        Me.cmbChucVu.TabIndex = 21
        '
        'dgvMACV
        '
        Me.dgvMACV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvMACV.Location = New System.Drawing.Point(770, 34)
        Me.dgvMACV.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvMACV.Name = "dgvMACV"
        Me.dgvMACV.RowHeadersWidth = 51
        Me.dgvMACV.Size = New System.Drawing.Size(282, 149)
        Me.dgvMACV.TabIndex = 22
        Me.dgvMACV.Visible = False
        '
        'lblTime
        '
        Me.lblTime.AutoSize = True
        Me.lblTime.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTime.Location = New System.Drawing.Point(12, 344)
        Me.lblTime.Name = "lblTime"
        Me.lblTime.Size = New System.Drawing.Size(43, 23)
        Me.lblTime.TabIndex = 23
        Me.lblTime.Text = "-- --"
        '
        'tmrGio
        '
        '
        'cbVisible
        '
        Me.cbVisible.AutoSize = True
        Me.cbVisible.Location = New System.Drawing.Point(770, 10)
        Me.cbVisible.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cbVisible.Name = "cbVisible"
        Me.cbVisible.Size = New System.Drawing.Size(177, 20)
        Me.cbVisible.TabIndex = 24
        Me.cbVisible.Text = "Ẩn/Hiện thông tin chức vụ"
        Me.cbVisible.UseVisualStyleBackColor = True
        '
        'NHANSU
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1068, 367)
        Me.Controls.Add(Me.cbVisible)
        Me.Controls.Add(Me.dgvMACV)
        Me.Controls.Add(Me.lblTime)
        Me.Controls.Add(Me.cmbChucVu)
        Me.Controls.Add(Me.btnTHOAT)
        Me.Controls.Add(Me.btnXOA)
        Me.Controls.Add(Me.btnSUA)
        Me.Controls.Add(Me.btnTHEM)
        Me.Controls.Add(Me.txtLuong)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txtDoanhThu)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.dtpNgayVaoLam)
        Me.Controls.Add(Me.dtpNgaySinh)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.cmbGioiTinh)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtHoVaTen)
        Me.Controls.Add(Me.txtMaNS)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dgvNS)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "NHANSU"
        Me.Text = "Quản lý nhân sự"
        CType(Me.dgvNS, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvMACV, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgvNS As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtMaNS As TextBox
    Friend WithEvents txtHoVaTen As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents cmbGioiTinh As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents dtpNgaySinh As DateTimePicker
    Friend WithEvents dtpNgayVaoLam As DateTimePicker
    Friend WithEvents Label6 As Label
    Friend WithEvents txtDoanhThu As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtLuong As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents btnTHEM As Button
    Friend WithEvents btnSUA As Button
    Friend WithEvents btnXOA As Button
    Friend WithEvents btnTHOAT As Button
    Friend WithEvents cmbChucVu As ComboBox
    Friend WithEvents dgvMACV As DataGridView
    Friend WithEvents lblTime As Label
    Friend WithEvents tmrGio As Timer
    Friend WithEvents cbVisible As CheckBox
End Class
