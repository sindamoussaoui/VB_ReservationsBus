Imports System.Security.Cryptography

Public Class Trajetbus
    Private Sub BtnAjouter_Click(sender As Object, e As EventArgs) Handles BtnAjouter.Click
        ErrorProvider1.Clear()
        Dim r As Reservations
        InitReservation(r)

        If LstLigne.SelectedIndex = -1 Then
            ErrorProvider1.SetError(LstLigne, "Veuillez selectionner un ligne!")
            Return
        End If
        If LstVilleDep.SelectedIndex = -1 Then
            ErrorProvider1.SetError(LstVilleDep, "Veuillez selectionner la ville de depart!")
            Return
        End If
        If LstVilleArrivee.SelectedIndex = -1 Then
            ErrorProvider1.SetError(LstVilleArrivee, "Veuillez selectionner la ville d'arrivée!")
            Return
        End If
        If LstVilleArrivee.Text = LstVilleDep.Text Then
            ErrorProvider1.SetError(LstVilleArrivee, " Veuillez selectionner une ville different!")
            Return
        End If
        If DTP_arv.Text = DTP_dep.Text Then
            ErrorProvider1.SetError(DTP_arv, " Veuillez selectionner deux temps differents!")
            Return
        End If
        If Num_places.Value = 0 Then
            ErrorProvider1.SetError(Num_places, " Veuillez selectionner au moins une place!")
            Return
        End If
        If Not Radio_regu.Checked AndAlso Not Radio_exp.Checked AndAlso Not Radio_Noctu.Checked Then
            ErrorProvider1.SetError(GB_type, " Veuillez selectionner un type!")
            Return
        End If

        If Chk_wifi.Checked Then r.Options.Add("Wifi")
        If Chk_Clima.Checked Then r.Options.Add("Climatisation")
        If Chk_etg.Checked Then r.Options.Add("Bus à étage")
        If Radio_regu.Checked Then
            r.type = "Régulier"
        ElseIf Radio_exp.Checked Then
            r.type = "Express"
        ElseIf Radio_Noctu.Checked Then
            r.type = "Nocturne"
        End If
        r.Options.Add(r.type)
        Dim optionsText As String = String.Join(", ", r.Options)
        r.ligne = LstLigne.Text
        r.villeDepart = LstVilleDep.Text
        r.villeArrivee = LstVilleArrivee.Text
        r.h_debut = DTP_dep.Text
        r.h_fin = DTP_arv.Text
        r.places = Num_places.Value

        If AjouterReservation(r) Then
            DGV_Reservation.Rows.Add(r.ligne, r.villeDepart, r.villeArrivee, r.h_debut, r.h_fin, r.places, optionsText)
            Init()
        Else
            MessageBox.Show("Il n’y a plus de place dans le bus.")
        End If
    End Sub
    Private Sub Init()
        ErrorProvider1.Clear()
        LstLigne.SelectedIndex = -1
        LstVilleDep.SelectedIndex = -1
        LstVilleArrivee.SelectedIndex = -1
        DTP_dep.Value = DateTime.Now
        DTP_arv.Value = DateTime.Now
        Num_places.Value = 0
        For Each ctrl As Control In GB_options.Controls
            If TypeOf ctrl Is CheckBox Then
                DirectCast(ctrl, CheckBox).Checked = False
            End If
        Next
        For Each ctrl As Control In GB_type.Controls
            If TypeOf ctrl Is RadioButton Then
                DirectCast(ctrl, RadioButton).Checked = False
            End If
        Next
    End Sub
    Private Sub BtnVider_Click(sender As Object, e As EventArgs) Handles BtnVider.Click
        DGV_Reservation.Rows.Clear()
        Init()
    End Sub

    Private Sub BtnAnnuler_Click(sender As Object, e As EventArgs) Handles BtnAnnuler.Click
        Init()
    End Sub
End Class
