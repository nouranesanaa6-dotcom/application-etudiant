<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm_etudiant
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
        components = New ComponentModel.Container()
        btn_ajout = New Button()
        txt1 = New TextBox()
        btn2 = New Button()
        lbl1 = New Label()
        lbl2 = New Label()
        lbl3 = New Label()
        txt2 = New TextBox()
        Txt3 = New TextBox()
        ErrorProvider1 = New ErrorProvider(components)
        dgvlistetudiant = New DataGridView()
        Noms = New DataGridViewTextBoxColumn()
        prenoms = New DataGridViewTextBoxColumn()
        notes = New DataGridViewTextBoxColumn()
        Button1 = New Button()
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvlistetudiant, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btn_ajout
        ' 
        btn_ajout.BackColor = SystemColors.ButtonShadow
        btn_ajout.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold)
        btn_ajout.ForeColor = SystemColors.ActiveCaptionText
        btn_ajout.Location = New Point(38, 348)
        btn_ajout.Name = "btn_ajout"
        btn_ajout.Size = New Size(106, 39)
        btn_ajout.TabIndex = 0
        btn_ajout.Text = "ajouter"
        btn_ajout.UseVisualStyleBackColor = False
        ' 
        ' txt1
        ' 
        txt1.Location = New Point(175, 149)
        txt1.Name = "txt1"
        txt1.Size = New Size(169, 23)
        txt1.TabIndex = 1
        ' 
        ' btn2
        ' 
        btn2.BackColor = SystemColors.ButtonShadow
        btn2.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold)
        btn2.ForeColor = SystemColors.ActiveCaptionText
        btn2.Location = New Point(304, 348)
        btn2.Name = "btn2"
        btn2.Size = New Size(106, 39)
        btn2.TabIndex = 2
        btn2.Text = "annuler"
        btn2.UseVisualStyleBackColor = False
        ' 
        ' lbl1
        ' 
        lbl1.AutoSize = True
        lbl1.Font = New Font("Segoe UI Emoji", 11.25F, FontStyle.Bold)
        lbl1.Location = New Point(51, 152)
        lbl1.Name = "lbl1"
        lbl1.Size = New Size(45, 20)
        lbl1.TabIndex = 3
        lbl1.Text = "Nom"
        ' 
        ' lbl2
        ' 
        lbl2.AutoSize = True
        lbl2.Font = New Font("Segoe UI Emoji", 11.25F, FontStyle.Bold)
        lbl2.Location = New Point(51, 209)
        lbl2.Name = "lbl2"
        lbl2.Size = New Size(66, 20)
        lbl2.TabIndex = 4
        lbl2.Text = "Prenom"
        ' 
        ' lbl3
        ' 
        lbl3.AutoSize = True
        lbl3.Font = New Font("Segoe UI Emoji", 11.25F, FontStyle.Bold)
        lbl3.Location = New Point(51, 276)
        lbl3.Name = "lbl3"
        lbl3.Size = New Size(46, 20)
        lbl3.TabIndex = 5
        lbl3.Text = "Note"
        ' 
        ' txt2
        ' 
        txt2.Location = New Point(175, 209)
        txt2.Name = "txt2"
        txt2.Size = New Size(169, 23)
        txt2.TabIndex = 6
        ' 
        ' Txt3
        ' 
        Txt3.Location = New Point(175, 268)
        Txt3.Name = "Txt3"
        Txt3.Size = New Size(169, 23)
        Txt3.TabIndex = 7
        ' 
        ' ErrorProvider1
        ' 
        ErrorProvider1.ContainerControl = Me
        ' 
        ' dgvlistetudiant
        ' 
        dgvlistetudiant.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvlistetudiant.Columns.AddRange(New DataGridViewColumn() {Noms, prenoms, notes})
        dgvlistetudiant.Location = New Point(477, 74)
        dgvlistetudiant.Name = "dgvlistetudiant"
        dgvlistetudiant.Size = New Size(427, 299)
        dgvlistetudiant.TabIndex = 8
        ' 
        ' Noms
        ' 
        Noms.HeaderText = "nom"
        Noms.Name = "Noms"
        ' 
        ' prenoms
        ' 
        prenoms.HeaderText = "prenom"
        prenoms.Name = "prenoms"
        ' 
        ' notes
        ' 
        notes.HeaderText = "note"
        notes.Name = "notes"
        ' 
        ' Button1
        ' 
        Button1.BackColor = SystemColors.ButtonShadow
        Button1.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold)
        Button1.ForeColor = SystemColors.ActiveCaptionText
        Button1.Location = New Point(175, 348)
        Button1.Name = "Button1"
        Button1.Size = New Size(106, 39)
        Button1.TabIndex = 9
        Button1.Text = "afficher"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' frm_etudiant
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(958, 450)
        Controls.Add(Button1)
        Controls.Add(dgvlistetudiant)
        Controls.Add(Txt3)
        Controls.Add(txt2)
        Controls.Add(lbl3)
        Controls.Add(lbl2)
        Controls.Add(lbl1)
        Controls.Add(btn2)
        Controls.Add(txt1)
        Controls.Add(btn_ajout)
        Name = "frm_etudiant"
        Text = "frm_etudiant"
        CType(ErrorProvider1, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvlistetudiant, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btn_ajout As Button
    Friend WithEvents txt1 As TextBox
    Friend WithEvents btn2 As Button
    Friend WithEvents lbl1 As Label
    Friend WithEvents lbl2 As Label
    Friend WithEvents lbl3 As Label
    Friend WithEvents txt2 As TextBox
    Friend WithEvents Txt3 As TextBox
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents dgvlistetudiant As DataGridView
    Friend WithEvents Button1 As Button
    Friend WithEvents Noms As DataGridViewTextBoxColumn
    Friend WithEvents prenoms As DataGridViewTextBoxColumn
    Friend WithEvents notes As DataGridViewTextBoxColumn

End Class
