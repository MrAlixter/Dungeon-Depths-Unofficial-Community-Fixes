Imports System.Runtime.InteropServices

Partial Public Class Game
    Private openMenu As Form

    ' Wait for UI input without polling. The caller resumes after the embedded menu closes.
    <DllImport("user32.dll")>
    Private Shared Function WaitMessage() As Boolean
    End Function

    Friend Sub ShowGameMenu(menu As Form)
        If openMenu IsNot Nothing Then Throw New InvalidOperationException("A game menu is already open.")

        Dim previousFocus = ActiveControl
        Dim background = Me.Controls.Cast(Of Control)().Where(Function(c) c.Enabled).ToArray()
        Dim finished As Boolean
        Using frame As New Panel With {.Name = "GameMenuFrame", .BackColor = Color.Black, .ForeColor = Color.White, .BorderStyle = BorderStyle.FixedSingle}
            Dim title As New Label With {.Dock = DockStyle.Top, .Height = 32, .TextAlign = ContentAlignment.MiddleLeft, .Padding = New Padding(6, 0, 0, 0)}
            Dim closeButton As New Button With {.Text = "Close", .Dock = DockStyle.Right, .Width = 72, .FlatStyle = FlatStyle.Flat}
            Dim body As New Panel With {.Dock = DockStyle.Fill, .AutoScroll = True}
            Dim footer As New FlowLayoutPanel With {.Dock = DockStyle.Bottom, .FlowDirection = FlowDirection.RightToLeft, .WrapContents = False, .Visible = False}
            title.Controls.Add(closeButton)
            frame.Controls.Add(body)
            frame.Controls.Add(footer)
            frame.Controls.Add(title)
            AddHandler closeButton.Click, Sub() menu.Close()

            ' Keep the form alive until the current click handler finishes. Some sales
            ' close the shop mid-transaction and still need its controls afterwards.
            Dim closing As FormClosingEventHandler =
                Sub(sender, e)
                    If e.Cancel Then Return
                    e.Cancel = True
                    finished = True
                End Sub
            Dim fit As EventHandler =
                Sub()
                    Dim available = Me.ClientSize
                    Dim width = Math.Min(available.Width, menu.Width + 2)
                    Dim desiredHeight = menu.Height + title.Height + If(footer.Visible, footer.Height, 0) + 2
                    If width < menu.Width + 2 Then desiredHeight += SystemInformation.HorizontalScrollBarHeight
                    Dim height = Math.Min(available.Height, desiredHeight)
                    If height < desiredHeight Then
                        width = Math.Min(available.Width, width + SystemInformation.VerticalScrollBarWidth)
                    End If
                    frame.SetBounds((available.Width - width) \ 2, (available.Height - height) \ 2, width, height)
                End Sub
            openMenu = menu
            Try
                For Each control In background
                    control.Enabled = False
                Next
                menu.TopLevel = False
                menu.FormBorderStyle = FormBorderStyle.None
                body.Controls.Add(menu)
                Me.Controls.Add(frame)
                frame.BringToFront()
                AddHandler menu.FormClosing, closing
                menu.Show()
                menu.Location = Point.Empty
                title.Text = menu.Text

                Dim bindings = TryCast(menu, Global.DungeonDepths.Controls)
                If bindings IsNot Nothing Then
                    Dim save = bindings.Button1
                    Dim cancel As New Button With {.Text = "Cancel", .Size = save.Size, .FlatStyle = save.FlatStyle, .Font = save.Font}
                    AddHandler cancel.Click, Sub() menu.Close()
                    footer.Height = save.Height + save.Margin.Vertical
                    footer.Controls.Add(cancel)
                    footer.Controls.Add(save)
                    footer.Visible = True
                End If

                AddHandler Me.ClientSizeChanged, fit
                AddHandler menu.SizeChanged, fit
                fit(Me, EventArgs.Empty)
                menu.Select()
                Do While Not finished AndAlso Not Me.IsDisposed AndAlso Not menu.IsDisposed
                    Application.DoEvents()
                    If Not finished AndAlso Not Me.IsDisposed AndAlso Not menu.IsDisposed Then WaitMessage()
                Loop
            Finally
                RemoveHandler menu.FormClosing, closing
                RemoveHandler menu.SizeChanged, fit
                RemoveHandler Me.ClientSizeChanged, fit
                menu.Hide()
                body.Controls.Remove(menu)
                openMenu = Nothing
                For Each control In background
                    If Not control.IsDisposed Then control.Enabled = True
                Next
                If previousFocus IsNot Nothing AndAlso previousFocus.CanFocus Then previousFocus.Focus()
            End Try
        End Using
    End Sub
End Class
