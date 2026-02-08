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
        dgvMahasiswa = New DataGridView()
        btnBaca = New Button()
        OpenFileDialog1 = New OpenFileDialog()
        btnPilihFile = New Button()
        infoFileName = New TextBox()
        btnClear = New Button()
        Label1 = New Label()
        CType(dgvMahasiswa, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgvMahasiswa
        ' 
        dgvMahasiswa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvMahasiswa.Location = New Point(59, 309)
        dgvMahasiswa.Name = "dgvMahasiswa"
        dgvMahasiswa.RowHeadersWidth = 51
        dgvMahasiswa.Size = New Size(466, 189)
        dgvMahasiswa.TabIndex = 0
        ' 
        ' btnBaca
        ' 
        btnBaca.BackColor = Color.FromArgb(CByte(0), CByte(192), CByte(0))
        btnBaca.FlatStyle = FlatStyle.Flat
        btnBaca.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnBaca.ForeColor = Color.White
        btnBaca.Location = New Point(59, 244)
        btnBaca.Name = "btnBaca"
        btnBaca.Size = New Size(104, 40)
        btnBaca.TabIndex = 1
        btnBaca.Text = "Baca Data"
        btnBaca.UseVisualStyleBackColor = False
        ' 
        ' OpenFileDialog1
        ' 
        OpenFileDialog1.FileName = "OpenFileDialog1"
        ' 
        ' btnPilihFile
        ' 
        btnPilihFile.Location = New Point(59, 195)
        btnPilihFile.Name = "btnPilihFile"
        btnPilihFile.Size = New Size(94, 29)
        btnPilihFile.TabIndex = 2
        btnPilihFile.Text = "Pilih File"
        btnPilihFile.UseVisualStyleBackColor = True
        ' 
        ' infoFileName
        ' 
        infoFileName.Enabled = False
        infoFileName.Location = New Point(159, 196)
        infoFileName.Name = "infoFileName"
        infoFileName.Size = New Size(233, 27)
        infoFileName.TabIndex = 3
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.FromArgb(CByte(192), CByte(0), CByte(0))
        btnClear.FlatStyle = FlatStyle.Flat
        btnClear.Font = New Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(169, 244)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(104, 40)
        btnClear.TabIndex = 4
        btnClear.Text = "Clear Data"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(59, 134)
        Label1.Name = "Label1"
        Label1.Size = New Size(324, 38)
        Label1.TabIndex = 5
        Label1.Text = "Data Mahasiswa Checker"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1334, 580)
        Controls.Add(Label1)
        Controls.Add(btnClear)
        Controls.Add(infoFileName)
        Controls.Add(btnPilihFile)
        Controls.Add(btnBaca)
        Controls.Add(dgvMahasiswa)
        Name = "Form1"
        Text = "Form1"
        CType(dgvMahasiswa, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents dgvMahasiswa As DataGridView
    Friend WithEvents btnBaca As Button
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents btnPilihFile As Button
    Friend WithEvents infoFileName As TextBox
    Friend WithEvents btnClear As Button
    Friend WithEvents Label1 As Label

End Class
