<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class KHOLK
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
        Me.btnTHOAT = New System.Windows.Forms.Button()
        Me.txtGia = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.cmbLoai = New System.Windows.Forms.ComboBox()
        Me.txtHangSX = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtTenSP = New System.Windows.Forms.TextBox()
        Me.txtMaLK = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dgvLK = New System.Windows.Forms.DataGridView()
        Me.lblTime = New System.Windows.Forms.Label()
        Me.tmrGio = New System.Windows.Forms.Timer(Me.components)
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.btnThem = New System.Windows.Forms.Button()
        CType(Me.dgvLK, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnTHOAT
        '
        Me.btnTHOAT.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTHOAT.Location = New System.Drawing.Point(763, 151)
        Me.btnTHOAT.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnTHOAT.Name = "btnTHOAT"
        Me.btnTHOAT.Size = New System.Drawing.Size(125, 43)
        Me.btnTHOAT.TabIndex = 27
        Me.btnTHOAT.Text = "VỀ MENU"
        Me.btnTHOAT.UseVisualStyleBackColor = True
        '
        'txtGia
        '
        Me.txtGia.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGia.Location = New System.Drawing.Point(562, 48)
        Me.txtGia.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtGia.Name = "txtGia"
        Me.txtGia.Size = New System.Drawing.Size(169, 30)
        Me.txtGia.TabIndex = 65
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(508, 46)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(48, 28)
        Me.Label8.TabIndex = 64
        Me.Label8.Text = "Giá:"
        '
        'cmbLoai
        '
        Me.cmbLoai.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbLoai.FormattingEnabled = True
        Me.cmbLoai.Items.AddRange(New Object() {"CASE", "TANNHIET", "CHIP", "GPU", "HDD", "MAIN", "MANHINH", "CHUOT", "BANPHIM", "TAINGHE", "PHUKIEN", "PSU", "RAM", "SSD"})
        Me.cmbLoai.Location = New System.Drawing.Point(60, 46)
        Me.cmbLoai.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbLoai.Name = "cmbLoai"
        Me.cmbLoai.Size = New System.Drawing.Size(111, 31)
        Me.cmbLoai.TabIndex = 62
        '
        'txtHangSX
        '
        Me.txtHangSX.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtHangSX.Location = New System.Drawing.Point(336, 46)
        Me.txtHangSX.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtHangSX.Name = "txtHangSX"
        Me.txtHangSX.Size = New System.Drawing.Size(166, 30)
        Me.txtHangSX.TabIndex = 61
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(177, 46)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(153, 28)
        Me.Label7.TabIndex = 60
        Me.Label7.Text = "Hãng sản xuất:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(5, 45)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(51, 28)
        Me.Label6.TabIndex = 59
        Me.Label6.Text = "Loại"
        '
        'txtTenSP
        '
        Me.txtTenSP.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTenSP.Location = New System.Drawing.Point(329, 10)
        Me.txtTenSP.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtTenSP.Name = "txtTenSP"
        Me.txtTenSP.Size = New System.Drawing.Size(402, 30)
        Me.txtTenSP.TabIndex = 55
        '
        'txtMaLK
        '
        Me.txtMaLK.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMaLK.Location = New System.Drawing.Point(91, 8)
        Me.txtMaLK.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtMaLK.Name = "txtMaLK"
        Me.txtMaLK.Size = New System.Drawing.Size(79, 30)
        Me.txtMaLK.TabIndex = 54
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(176, 8)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(147, 28)
        Me.Label2.TabIndex = 53
        Me.Label2.Text = "Tên sản phẩm:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(5, 8)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(76, 28)
        Me.Label1.TabIndex = 52
        Me.Label1.Text = "Mã LK:"
        '
        'dgvLK
        '
        Me.dgvLK.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLK.Location = New System.Drawing.Point(12, 83)
        Me.dgvLK.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvLK.Name = "dgvLK"
        Me.dgvLK.RowHeadersWidth = 51
        Me.dgvLK.Size = New System.Drawing.Size(733, 372)
        Me.dgvLK.TabIndex = 66
        '
        'lblTime
        '
        Me.lblTime.AutoSize = True
        Me.lblTime.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTime.Location = New System.Drawing.Point(12, 458)
        Me.lblTime.Name = "lblTime"
        Me.lblTime.Size = New System.Drawing.Size(43, 23)
        Me.lblTime.TabIndex = 67
        Me.lblTime.Text = "-- --"
        '
        'tmrGio
        '
        '
        'btnXoa
        '
        Me.btnXoa.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnXoa.Location = New System.Drawing.Point(763, 104)
        Me.btnXoa.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(125, 43)
        Me.btnXoa.TabIndex = 70
        Me.btnXoa.Text = "XOÁ"
        Me.btnXoa.UseVisualStyleBackColor = True
        '
        'btnSua
        '
        Me.btnSua.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSua.Location = New System.Drawing.Point(763, 57)
        Me.btnSua.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(125, 43)
        Me.btnSua.TabIndex = 69
        Me.btnSua.Text = "SỬA"
        Me.btnSua.UseVisualStyleBackColor = True
        '
        'btnThem
        '
        Me.btnThem.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnThem.Location = New System.Drawing.Point(763, 10)
        Me.btnThem.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(125, 43)
        Me.btnThem.TabIndex = 68
        Me.btnThem.Text = "THÊM"
        Me.btnThem.UseVisualStyleBackColor = True
        '
        'KHOLK
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(905, 478)
        Me.Controls.Add(Me.btnXoa)
        Me.Controls.Add(Me.btnSua)
        Me.Controls.Add(Me.btnThem)
        Me.Controls.Add(Me.lblTime)
        Me.Controls.Add(Me.dgvLK)
        Me.Controls.Add(Me.txtGia)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.cmbLoai)
        Me.Controls.Add(Me.txtHangSX)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txtTenSP)
        Me.Controls.Add(Me.txtMaLK)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnTHOAT)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "KHOLK"
        Me.Text = "Quản lý kho hàng"
        CType(Me.dgvLK, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnTHOAT As Button
    Friend WithEvents txtGia As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents cmbLoai As ComboBox
    Friend WithEvents txtHangSX As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtTenSP As TextBox
    Friend WithEvents txtMaLK As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvLK As DataGridView
    Friend WithEvents lblTime As Label
    Friend WithEvents tmrGio As Timer
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnThem As Button
End Class
