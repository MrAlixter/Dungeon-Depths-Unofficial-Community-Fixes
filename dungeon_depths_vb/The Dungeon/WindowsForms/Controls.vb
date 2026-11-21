Imports System.IO

Public Class Controls
    Dim keys As List(Of TextBox) = New List(Of TextBox)
    Dim defKeys = "".ToCharArray
    Private Sub Controls_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DDUtils.resizeForm(Me)
        Me.CenterToParent()

        Dim bindings = ControlBindings.ReadNames()
        keys.Clear()

        'scale to the screen size
        For i = 0 To Me.Controls.count - 1
            If Me.Controls(i).GetType Is GetType(TextBox) And Not Me.Controls(i).Name.Contains("Selection") Then
                AddHandler Me.Controls(i).KeyDown, AddressOf txtChanged
                AddHandler DirectCast(Me.Controls(i), TextBox).PreviewKeyDown, AddressOf previewBindingKey
                AddHandler Me.Controls(i).Click, AddressOf txt_Click
                keys.Add(Me.Controls(i))
                Me.Controls(i).Text = bindings(keys.Count - 1)
            End If
        Next

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim bindings = keys.Select(Function(box) box.Text).ToArray()
        Dim parsed As List(Of Keys) = Nothing
        Dim duplicate As String = Nothing
        ' Validate the whole mapping before opening any file for writing.
        If Not ControlBindings.TryParse(bindings, parsed, duplicate) Then
            If duplicate Is Nothing Then
                DDError.invalidControlKeyError()
            Else
                DDError.controlKeyInUseError(duplicate)
            End If
            Exit Sub
        End If

        Try
            ControlBindings.WriteNames(bindings)
        Catch ex As IOException
            MessageBox.Show("Could not save controls. Your previous settings were kept. Please try again.", "Controls")
            Exit Sub
        Catch ex As UnauthorizedAccessException
            MessageBox.Show("Could not save controls. Check that the game folder is writable and try again.", "Controls")
            Exit Sub
        End Try
        Me.Close()
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub previewBindingKey(sender As Object, e As PreviewKeyDownEventArgs)
        If e.KeyCode = System.Windows.Forms.Keys.Escape Then e.IsInputKey = True
    End Sub

    Function parseKey(ByVal k As String) As String
        Select Case k
            Case "Oem1"
                Return "OemSemicolon"
            Case "OemSemicolon"
                Return "OemSemicolon"
                '----------------------------------------'
            Case "Oem5"
                Return "OemBackslash"
            Case "OemBackslash"
                Return "OemBackslash"
                '----------------------------------------'
            Case "Oem6"
                Return "OemCloseBrackets"
            Case "OemCloseBrackets"
                Return "OemCloseBrackets"
                '----------------------------------------'
            Case "Oem7"
                Return "OemQuotes"
            Case "OemQuotes"
                Return "OemQuotes"
                '----------------------------------------'
            Case "OemMinus"
                Return "OemMinus"
                '----------------------------------------'
            Case "Oemplus"
                Return "Oemplus"
                '----------------------------------------'
            Case "OemOpenBrackets"
                Return "OemOpenBrackets"
                '----------------------------------------'
            Case "Oemcomma"
                Return "Oemcomma"
                '----------------------------------------'
            Case "OemPeriod"
                Return "OemPeriod"
                '----------------------------------------'
            Case "OemQuestion"
                Return "OemQuestion"
                '----------------------------------------'
            Case "NumPad1"
                Return "NumPad1"
                '----------------------------------------'
            Case "NumPad2"
                Return "NumPad2"
                '----------------------------------------'
            Case "NumPad3"
                Return "NumPad3"
                '----------------------------------------'
            Case "NumPad4"
                Return "NumPad4"
                '----------------------------------------'
            Case "NumPad5"
                Return "NumPad5"
                '----------------------------------------'
            Case "NumPad6"
                Return "NumPad6"
                '----------------------------------------'
            Case "NumPad7"
                Return "NumPad7"
                '----------------------------------------'
            Case "NumPad8"
                Return "NumPad8"
                '----------------------------------------'
            Case "NumPad9"
                Return "NumPad9"
                '----------------------------------------'
            Case "NumPad0"
                Return "NumPad0"
                '----------------------------------------'
            Case "Back", "Escape"
                Return k
                '----------------------------------------'
            Case "D1"
                Return "D1"
                '----------------------------------------'
            Case "D2"
                Return "D2"
                '----------------------------------------'
            Case "D3"
                Return "D3"
                '----------------------------------------'
            Case "D4"
                Return "D4"
                '----------------------------------------'
            Case "D5"
                Return "D5"
                '----------------------------------------'
            Case "D6"
                Return "D6"
                '----------------------------------------'
            Case "D7"
                Return "D7"
                '----------------------------------------'
            Case "D8"
                Return "D8"
                '----------------------------------------'
            Case "D9"
                Return "D9"
                '----------------------------------------'
            Case "D0"
                Return "D0"
                '----------------------------------------'
            Case "Back"
                Return "Back"
            Case Else
                If "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray.Contains(k.ToString.ToUpper) And k.Length = 1 Then Return k.ToString.ToUpper
                Return "Invalid"
        End Select
    End Function
    Private Sub txtChanged(sender As TextBox, e As KeyEventArgs)
        If e.KeyData.ToString.Equals("Tab") Then
            sender.Text = "Invalid"
        End If
        sender.Text = parseKey(e.KeyData.ToString)
        e.SuppressKeyPress = True
        Label2.Select()
    End Sub
    Private Sub txt_Click(sender As TextBox, e As EventArgs)
        sender.Text = ""
    End Sub
End Class

' File order matches the controls editor; Game reverses it for command indices.
Friend Class ControlBindings
    Public Shared Function DefaultNames() As String()
        Return {"OemQuestion", "N", "Y", "M", "OemQuotes", "L", "K", "J", "P", "U", "Q",
                "B", "V", "C", "Z", "X", "T", "OemSemicolon", "D", "A", "S", "W", "Escape"}
    End Function

    Public Shared Function TryParse(names As String(), ByRef parsed As List(Of Keys), ByRef duplicate As String) As Boolean
        parsed = New List(Of Keys)
        duplicate = Nothing
        If names.Length <> DefaultNames().Length Then Return False
        For i As Integer = 0 To names.Length - 1
            Dim binding = names(i)
            Dim key As Keys
            If Not [Enum].TryParse(binding, True, key) OrElse
                (key = Keys.None AndAlso i <> names.Length - 1) OrElse
                Not [Enum].IsDefined(GetType(Keys), key) Then Return False
            If parsed.Contains(key) Then
                duplicate = binding
                Return False
            End If
            parsed.Add(key)
        Next
        Return True
    End Function

    Public Shared Function ReadNames() As String()
        Try
            Dim names = File.ReadAllLines("configs.ave")
            Dim parsed As List(Of Keys) = Nothing
            Dim duplicate As String = Nothing
            ' Older files have only the 22 gameplay keys. Preserve their order.
            If names.Length = DefaultNames().Length - 1 Then
                names = names.Concat({"None"}).ToArray()
                If TryParse(names, parsed, duplicate) AndAlso Not parsed.Contains(Keys.Escape) Then
                    names(names.Length - 1) = "Escape"
                End If
            End If
            If TryParse(names, parsed, duplicate) Then Return names
        Catch ex As IOException
        Catch ex As UnauthorizedAccessException
        End Try
        ' Keep a damaged file intact until the player explicitly saves new settings.
        Return DefaultNames()
    End Function

    Public Shared Sub WriteNames(names As String())
        Dim filename = "configs.ave"
        Dim temporary = filename & "." & Guid.NewGuid().ToString("N") & ".tmp"
        Try
            File.WriteAllLines(temporary, names)
            If File.Exists(filename) Then
                File.Replace(temporary, filename, filename & ".bak")
            Else
                File.Move(temporary, filename)
            End If
        Finally
            Try
                If File.Exists(temporary) Then File.Delete(temporary)
            Catch ex As IOException
            Catch ex As UnauthorizedAccessException
            End Try
        End Try
    End Sub
End Class
