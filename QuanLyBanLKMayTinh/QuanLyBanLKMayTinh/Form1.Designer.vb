<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnNS = New System.Windows.Forms.Button()
        Me.btnLK = New System.Windows.Forms.Button()
        Me.btnKH = New System.Windows.Forms.Button()
        Me.btnHD = New System.Windows.Forms.Button()
        Me.btnThoat = New System.Windows.Forms.Button()
        Me.lblTime = New System.Windows.Forms.Label()
        Me.tmrGio = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 7)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(583, 45)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "QUẢN LÝ BÁN LINH KIỆN MÁY TÍNH"
        '
        'btnNS
        '
        Me.btnNS.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnNS.Location = New System.Drawing.Point(12, 55)
        Me.btnNS.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnNS.Name = "btnNS"
        Me.btnNS.Size = New System.Drawing.Size(187, 45)
        Me.btnNS.TabIndex = 1
        Me.btnNS.Text = "NHÂN SỰ"
        Me.btnNS.UseVisualStyleBackColor = True
        '
        'btnLK
        '
        Me.btnLK.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLK.Location = New System.Drawing.Point(205, 55)
        Me.btnLK.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnLK.Name = "btnLK"
        Me.btnLK.Size = New System.Drawing.Size(187, 45)
        Me.btnLK.TabIndex = 2
        Me.btnLK.Text = "KHO LINH KIỆN"
        Me.btnLK.UseVisualStyleBackColor = True
        '
        'btnKH
        '
        Me.btnKH.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnKH.Location = New System.Drawing.Point(12, 104)
        Me.btnKH.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnKH.Name = "btnKH"
        Me.btnKH.Size = New System.Drawing.Size(187, 45)
        Me.btnKH.TabIndex = 3
        Me.btnKH.Text = "KHÁCH HÀNG"
        Me.btnKH.UseVisualStyleBackColor = True
        '
        'btnHD
        '
        Me.btnHD.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHD.Location = New System.Drawing.Point(205, 104)
        Me.btnHD.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnHD.Name = "btnHD"
        Me.btnHD.Size = New System.Drawing.Size(187, 45)
        Me.btnHD.TabIndex = 4
        Me.btnHD.Text = "HOÁ ĐƠN"
        Me.btnHD.UseVisualStyleBackColor = True
        '
        'btnThoat
        '
        Me.btnThoat.BackColor = System.Drawing.Color.Red
        Me.btnThoat.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnThoat.Location = New System.Drawing.Point(398, 55)
        Me.btnThoat.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnThoat.Name = "btnThoat"
        Me.btnThoat.Size = New System.Drawing.Size(187, 94)
        Me.btnThoat.TabIndex = 6
        Me.btnThoat.Text = "THOÁT"
        Me.btnThoat.UseVisualStyleBackColor = False
        '
        'lblTime
        '
        Me.lblTime.AutoSize = True
        Me.lblTime.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTime.Location = New System.Drawing.Point(16, 164)
        Me.lblTime.Name = "lblTime"
        Me.lblTime.Size = New System.Drawing.Size(43, 23)
        Me.lblTime.TabIndex = 24
        Me.lblTime.Text = "-- --"
        '
        'tmrGio
        '
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(650, 209)
        Me.Controls.Add(Me.lblTime)
        Me.Controls.Add(Me.btnThoat)
        Me.Controls.Add(Me.btnHD)
        Me.Controls.Add(Me.btnKH)
        Me.Controls.Add(Me.btnLK)
        Me.Controls.Add(Me.btnNS)
        Me.Controls.Add(Me.Label1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "Form1"
        Me.Text = "Computer Parts Manager"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btnNS As Button
    Friend WithEvents btnLK As Button
    Friend WithEvents btnKH As Button
    Friend WithEvents btnHD As Button
    Friend WithEvents btnThoat As Button
    Friend WithEvents lblTime As Label
    Friend WithEvents tmrGio As Timer

End Class
