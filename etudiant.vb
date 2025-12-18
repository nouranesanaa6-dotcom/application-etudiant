Module ModuleEtudiant
    Public Structure Etudiant
        Dim note As Double
        Dim nom As String
        Dim prenom As String
    End Structure
    Public ListEtudiant As New List(Of Etudiant)
    Function ajouter(et As Etudiant)
        If Not existe(et.nom) Then
            ListEtudiant.Add(et)
            MsgBox("ajout avec succés")
        Else
            MsgBox("cet éleve est déja là")
        End If

    End Function
    Function existe(ch As String)
        Dim test As Boolean = False
        For Each et As Etudiant In ListEtudiant
            If et.nom = ch Then
                test = True
                MsgBox("bara alaab b3id")
            End If
        Next
        Return test
    End Function


End Module
