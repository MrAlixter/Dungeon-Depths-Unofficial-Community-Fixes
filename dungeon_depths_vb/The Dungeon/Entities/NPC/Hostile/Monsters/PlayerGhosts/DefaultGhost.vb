Public Class DefaultGhost
    Inherits PlayerGhost

    Public Shadows Const BASE_NAME As String = "Default Ghost"

    '| - LOADING THE GHOST - |
    Protected Overrides Function loadGhost() As Boolean
        'personal information
        first_name = "Amber"
        deathfloor = Game.currFloor.floorNumber - 1
        class_name = "Bimbo"
        name = first_name & " the " & redefineClassName(class_name)

        'stats
        health = 1.0
        maxHealth = 60
        attack = 20
        maxMana = 20
        defense = 10
        speed = 20
        will = 25

        'portrait
        sex_bool = True
        eye_ind = New Tuple(Of Integer, Boolean, Boolean)(56, True, True)
        haircolor = DDUtils.cShift(BimboTF.bimboyellow2, Color.OrangeRed, 15)

        'inventory

        Return True
    End Function
End Class
