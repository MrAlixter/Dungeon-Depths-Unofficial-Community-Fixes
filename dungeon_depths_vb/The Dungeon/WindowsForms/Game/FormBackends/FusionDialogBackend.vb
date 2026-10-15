Public Enum TypeOfFusion
    CRYSTAL_FUSION
    SPOT_FUSION
    SUCCESSFUL
End Enum

Public Class FusionDialogBackend
    Shared possibleFusions As Dictionary(Of Integer, Player) = New Dictionary(Of Integer, Player)
    Shared fType As TypeOfFusion = TypeOfFusion.CRYSTAL_FUSION
    Shared Sub btnOKOnClick(sender As Object, e As EventArgs, ByRef p As Player)
        Dim slot = getSaveInd(Game.cboxFusionTarget.SelectedIndex)
        If slot < 1 Then Return
        Dim saved = Game.getPlayerFromFile("saves/s" & slot & ".ave")
        If saved Is Nothing Then
            TextEvent.push("This saved character could not be read. Please reopen the fusion menu.")
            Return
        End If
        Dim p2 = saved.Item1

        If fType = TypeOfFusion.CRYSTAL_FUSION Then
            TextEvent.push(p.name & " takes the fusion crystal in both hands as they glance over at " & p2.name & _
                   ", who nods in confirmation.  " & p.name & " then snaps the crystal in half, keeping one half " & _
                   "and tossing the other to " & p2.name & ".  Once separated, the shards begin glowing and pulling towards " & _
                   "each other, pulling the two with them.  As the shards gets closer, their attraction increases, and soon " & _
                   "the crystal is whole again.  The second that the two pieces reunite, their glow becomes blinding, engulfing" & _
                   " both explorers." & vbCrLf & _
                   p.name & " and " & p2.name & " fuse together to form " & FusionCrystal.nameFusion(p.name, p2.name) & _
                   ", a superior explorer!  The change is permenant, though fortunately " & p2.name & _
                   "'s known spells and forms are retained.")

            Dim fuPlay As Player = possibleFusions(possibleFusions.Keys(Game.cboxFusionTarget.SelectedIndex))

            FusionCrystal.finalizeFusion(fuPlay, p, p2)

            Game.updatable_queue.clear()




            fuPlay.sState.save(fuPlay)
            fuPlay.pState.save(fuPlay)

            p = fuPlay

            EquipmentDialogBackend.armorChange(fuPlay, Game.cboxFusionArmor.Text)
            EquipmentDialogBackend.weaponChange(fuPlay, Game.cboxFusionWeapon.Text)
            Equipment.accChange(fuPlay, Game.cboxFusionAccessory.Text)

            fuPlay.drawPort()

            fType = TypeOfFusion.SUCCESSFUL
        ElseIf fType = TypeOfFusion.SPOT_FUSION Then
            p.perks(perk.isspotfused) = 115
            Polymorph.transform(p, "Fusion")
            TextEvent.push(p.name & " and " & p2.name & " fuse together to form " & FusionCrystal.nameFusion(p.name, p2.name) & ", a superior explorer!")

            p = SpotFusion.Fusion(p, p2)
            p.inv.invNeedsUDate = True
            p.UIupdate()

            EquipmentDialogBackend.armorChange(p, Game.cboxFusionArmor.Text)
            EquipmentDialogBackend.weaponChange(p, Game.cboxFusionWeapon.Text)
            Equipment.accChange(p, Game.cboxFusionAccessory.Text)

            p.drawPort()

            fType = TypeOfFusion.SUCCESSFUL
        End If

        fromPNL(p)
    End Sub
    Shared Sub btnCancelOnClick(sender As Object, e As EventArgs, ByRef p As Player)
        fromPNL(p)
    End Sub

    Shared Sub updateDisplay(ByVal p1 As Player, ByVal p2 As Player)
        Dim fuPlay As Player = possibleFusions(possibleFusions.Keys(Game.cboxFusionTarget.SelectedIndex))

        Game.cboxFusionArmor.Items.Clear()
        For Each a In getArmor(p1, p2)
            Game.cboxFusionArmor.Items.Add(a)
        Next

        Game.cboxFusionWeapon.Items.Clear()
        For Each a In getWeapon(p1, p2)
            Game.cboxFusionWeapon.Items.Add(a)
        Next

        Game.cboxFusionAccessory.Items.Clear()
        For Each a In getAcce(p1, p2)
            Game.cboxFusionAccessory.Items.Add(a)
        Next

        EquipmentDialogBackend.armorChange(fuPlay, "Naked", False)

        Game.lblFusionLVL.Text = "Level " & fuPlay.level
        Game.lblFusionHP.Text = "Max HP = " & fuPlay.getMaxHealth
        Game.lblFusionMP.Text = "Max MP = " & fuPlay.getMaxMana
        Game.lblFusionATK.Text = "ATK = " & fuPlay.getATK
        Game.lblFusionDEF.Text = "DEF = " & fuPlay.getDEF
        Game.lblFusionSPD.Text = "SPD = " & fuPlay.getSPD
        Game.lblFusionWill.Text = "WILL = " & fuPlay.getWIL
        Game.lblFusionLust.Text = "LUST = " & fuPlay.getLust

        Game.picFusionPort.BackgroundImage = fuPlay.prt.draw()
    End Sub

    Shared Function getSaveInd(ByVal i As Integer) As Integer
        If i < 0 OrElse i >= possibleFusions.Count Then Return -1
        Return possibleFusions.Keys(i)
    End Function

    Shared Sub getFusionTargets(ByVal p As Player)
        possibleFusions.Clear()
        Game.cboxFusionTarget.Items.Clear()

        For i = 1 To 10
            Dim saveName = "saves/s" & i & ".ave"

            If Not System.IO.File.Exists(saveName) And Not System.IO.File.Exists(saveName + "x") Then Continue For

            Dim save = Game.getPlayerFromFile(saveName)
            If save Is Nothing Then Continue For

            Dim p2 As Player = save.Item1

            If save.Item2 <> Game.version Or
                p2.perks(perk.polymorphed) > -1 Or
                (p2.className.Equals("Magical Girl") Or p2.className.Contains("Valkyrie")) Then Continue For

            If p2.getName.Equals(p.getName) Then Continue For

            Game.cboxFusionTarget.Items.Add(p2.name & " ( Save Slot " & i & " )")

            possibleFusions.Add(i, getFusion(p, p2, fType))

            'MsgBox(p.getName)
        Next
    End Sub
    Private Shared Function getFusion(ByVal p1 As Player, ByVal p2 As Player, ByVal t As TypeOfFusion) As Player
        If t = TypeOfFusion.SPOT_FUSION Then
            Return p2
        Else
            Return FusionCrystal.Fusion(p1, p2)
        End If
    End Function
    Shared Function getArmor(ByVal p1 As Player, ByVal p2 As Player) As List(Of String)
        Dim out = New List(Of String)

        For Each i In p1.inv.getArmors.Item1
            If ((Not p1.inv.item(i) Is Nothing AndAlso p1.inv.item(i).count > 0) Or p1.inv.item(i) Is Nothing) And Not out.Contains(i) Then out.Add(i)
        Next

        If fType = TypeOfFusion.SPOT_FUSION Then Return out

        For Each i In p2.inv.getArmors.Item1
            If ((Not p2.inv.item(i) Is Nothing AndAlso p2.inv.item(i).count > 0) Or p2.inv.item(i) Is Nothing) And Not out.Contains(i) Then out.Add(i)
        Next

        Return out
    End Function
    Shared Function getWeapon(ByVal p1 As Player, ByVal p2 As Player) As List(Of String)
        Dim out = New List(Of String)

        For Each i In p1.inv.getWeapons.Item1
            If ((Not p1.inv.item(i) Is Nothing AndAlso p1.inv.item(i).count > 0) Or p1.inv.item(i) Is Nothing) And Not out.Contains(i) Then out.Add(i)
        Next

        If fType = TypeOfFusion.SPOT_FUSION Then Return out

        For Each i In p2.inv.getWeapons.Item1
            If ((Not p2.inv.item(i) Is Nothing AndAlso p2.inv.item(i).count > 0) Or p2.inv.item(i) Is Nothing) And Not out.Contains(i) Then out.Add(i)
        Next

        Return out
    End Function
    Shared Function getAcce(ByVal p1 As Player, ByVal p2 As Player) As List(Of String)
        Dim out = New List(Of String)

        For Each i In p1.inv.getAccesories.Item1
            If ((Not p1.inv.item(i) Is Nothing AndAlso p1.inv.item(i).count > 0) Or p1.inv.item(i) Is Nothing) And Not out.Contains(i) Then out.Add(i)
        Next

        If fType = TypeOfFusion.SPOT_FUSION Then Return out

        For Each i In p2.inv.getAccesories.Item1
            If ((Not p2.inv.item(i) Is Nothing AndAlso p2.inv.item(i).count > 0) Or p2.inv.item(i) Is Nothing) And Not out.Contains(i) Then out.Add(i)
        Next

        Return out
    End Function

    Shared Function isFusionPossible(ByVal p As Player)
        Return possibleFusions.count > 0 And Transformation.canBeTFed(p)
    End Function
    Shared Sub toPNL(ByRef p As Player, ByVal fusionType As TypeOfFusion)
        Game.closeLblEvent()

        fType = fusionType
        Game.player1.canMoveFlag = False

        getFusionTargets(p)

        If Not isFusionPossible(p) Then
            TextEvent.push("You can not fuse at the moment!")
            fromPNL(p)
            Exit Sub
        End If

        Game.cboxFusionTarget.SelectedIndex = 0
        Game.cboxFusionArmor.SelectedIndex = 0
        Game.cboxFusionWeapon.SelectedIndex = 0
        Game.cboxFusionAccessory.SelectedIndex = 0

        Game.pnlFusion.Location = New Point(65, Game.pnlFusion.Location.Y)
        If fType = TypeOfFusion.CRYSTAL_FUSION Then Game.lblFusionDisclaimer.Visible = True Else Game.lblFusionDisclaimer.Visible = False
        Game.pnlFusion.Visible = True
    End Sub
    Shared Sub fromPNL(ByRef p As Player)
        Game.player1.canMoveFlag = True
        If fType = TypeOfFusion.SPOT_FUSION Then p.stamina += 50
        If fType = TypeOfFusion.CRYSTAL_FUSION Then p.inv.add("Fusion_Crystal", 1)
        p.UIupdate()
        Game.pnlFusion.Visible = False
    End Sub
End Class
