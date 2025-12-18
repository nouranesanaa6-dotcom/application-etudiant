Public Class frm_etudiant
    Private Sub btn_ajout_Click(sender As Object, e As EventArgs) Handles btn_ajout.Click

        Dim test As Boolean = True
        Dim note As Double
        Dim nom As String
        Dim prenom As String
        Dim Etu As Etudiant

        ErrorProvider1.Clear()
        nom = txt1.Text.Trim()
        prenom = txt2.Text.Trim()
        note = CDbl(Txt3.Text)

        If nom = "" Then
            ErrorProvider1.SetError(txt1, "veuillez indiquer le nom")
            test = False
        End If


        If prenom = "" Then
            ErrorProvider1.SetError(txt2, "veuillez indiquer le prenom")
            test = False
        End If
        If Not Double.TryParse(Txt3.Text, note) Then
            ErrorProvider1.SetError(Txt3, "entrz une note numérique")

        End If


        If note < 0 OrElse note > 20 Then
            ErrorProvider1.SetError(Txt3, "veuillez indiquer la note")
            test = False
        End If


        If test Then
            Etu.nom = nom
            Etu.prenom = prenom
            Etu.note = note
            ajouter(Etu)

        End If

    End Sub

    Private Sub Txt3_TextChanged(sender As Object, e As KeyPressEventArgs) Handles Txt3.KeyPress
        MsgBox("vous avez clique" & e.KeyChar)
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso
            e.KeyChar <> "." Then
            e.Handled = True
        End If

    End Sub

    Private Sub gd()
        vlistetudiant_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvlistetudiant.CellContentClick

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        dgvlistetudiant.Rows.Clear()

        If ListEtudiant.Count = 0 Then
            MsgBox("aucun etud enregitré", "information")
            Exit Sub
        End If

        For Each et As Etudiant In ListEtudiant
            dgvlistetudiant.Rows.Add(et.nom, et.prenom, et.note)
        Next

    End Sub
End Class
