Imports System.Runtime.InteropServices

Partial Public Class Game
    Private openMenu As Form
    Private closeMenuKey As Keys = Keys.Escape
    Private fullscreenSurface As Panel
    Private ReadOnly originalGameplayBounds As New Dictionary(Of Control, Rectangle)
    Private changingFullscreen As Boolean

    Private windowedBounds As Rectangle
    Private windowedClientSize As Size
    Private windowedBorder As FormBorderStyle
    Private windowedScreenSize As String

    Private Shared ReadOnly panelFill As Color = Color.FromArgb(21, 26, 31)
    Private Shared ReadOnly insetFill As Color = Color.FromArgb(13, 17, 20)
    Private Shared ReadOnly frameLine As Color = Color.FromArgb(64, 73, 79)
    Private Shared ReadOnly buttonFill As Color = Color.FromArgb(32, 40, 47)
    Private Shared ReadOnly selectionFill As Color = Color.FromArgb(48, 60, 66)
    Private Shared ReadOnly textInk As Color = Color.FromArgb(235, 231, 220)
    Private Shared ReadOnly accentInk As Color = Color.FromArgb(212, 188, 128)

    Private Sub ApplyGameAppearance()
        ApplyButtonAppearance(Me)
        For Each heading In {lblNameTitle, lblStats, lblInventory}
            heading.BackColor = panelFill
            heading.ForeColor = accentInk
        Next
        For Each statusPanel In {pnlStats, pnlMeter}
            statusPanel.BackgroundImage = Nothing
            statusPanel.BackColor = insetFill
        Next
        For Each list In {lstLog, lstInventory}
            list.BackColor = insetFill
            list.ForeColor = textInk
            list.BorderStyle = BorderStyle.None
        Next

        AddHandler picStart.VisibleChanged, Sub()
                                               ' Loading and new-game setup draw the board once tile images are ready.
                                               If Not changingFullscreen Then UpdateWideLayout(redrawBoard:=False)
                                               GameplaySurface.Invalidate()
                                           End Sub
    End Sub

    Private Shared Sub ApplyButtonAppearance(container As Control)
        For Each child As Control In container.Controls
            Dim button = TryCast(child, Button)
            ' Replace the default white chrome. Keep buttons with gameplay-specific colors.
            If button IsNot Nothing AndAlso button.BackColor = SystemColors.Window Then StyleButton(button)
            ApplyButtonAppearance(child)
        Next
    End Sub

    Private Shared Sub StyleButton(button As Button)
        button.UseVisualStyleBackColor = False
        button.FlatStyle = FlatStyle.Flat
        button.BackColor = buttonFill
        button.ForeColor = textInk
        button.FlatAppearance.BorderColor = frameLine
        button.FlatAppearance.MouseOverBackColor = selectionFill
        button.FlatAppearance.MouseDownBackColor = insetFill
        AddHandler button.Paint, AddressOf PaintDisabledButton
    End Sub

    Private Shared Sub PaintDisabledButton(sender As Object, e As PaintEventArgs)
        Dim button = DirectCast(sender, Button)
        If button.Enabled Then Return

        ' WinForms uses a very dark system text color on disabled flat buttons.
        ' Repaint their interior so disabled actions are muted but still readable.
        Dim interior = Rectangle.Inflate(button.ClientRectangle, -1, -1)
        Using fill As New SolidBrush(insetFill)
            e.Graphics.FillRectangle(fill, interior)
        End Using
        TextRenderer.DrawText(e.Graphics, button.Text, button.Font, interior, Color.FromArgb(153, 160, 160),
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or
                              TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix)
    End Sub

    Private Const logFramePadding As Integer = 3
    Private Function SidebarBottom() As Integer
        Return Math.Max(btnIns.Bottom, btnUse.Bottom) + 5
    End Function

    Private Sub PaintGameRegions(sender As Object, e As PaintEventArgs) Handles Me.Paint
        If picStart.Visible OrElse sender IsNot GameplaySurface Then Return

        ' Draw around the controls at their current scale. The map itself stays black
        ' beyond explored tiles, and the background never intercepts mouse input.
        Dim sidebar = Rectangle.FromLTRB(lblNameTitle.Left - 8, lblNameTitle.Top - 5,
                                          Math.Max(pnlMeter.Right, lstInventory.Right) + 5,
                                          SidebarBottom())
        Dim mapFrame = Rectangle.Inflate(picBoard.Bounds, 2, 2)
        Dim logFrame = Rectangle.Inflate(lstLog.Bounds, logFramePadding, logFramePadding)
        Using fill As New SolidBrush(panelFill), line As New Pen(frameLine)
            e.Graphics.FillRectangle(fill, sidebar)
            e.Graphics.FillRectangle(fill, logFrame)
            e.Graphics.DrawRectangle(line, sidebar)
            e.Graphics.DrawRectangle(line, mapFrame)
            e.Graphics.DrawRectangle(line, logFrame)
        End Using
    End Sub

    Private ReadOnly Property GameplaySurface As Control
        Get
            If fullscreenSurface IsNot Nothing Then Return fullscreenSurface
            Return Me
        End Get
    End Property

    ' Game positions are relative to its existing layout, including in fullscreen.
    Friend ReadOnly Property GameplaySize As Size
        Get
            Return If(fullscreenSurface Is Nothing, Me.Size, windowedBounds.Size)
        End Get
    End Property

    Private Function HandleFullscreenShortcut(message As Message, keyData As Keys) As Boolean
        Const WM_KEYDOWN As Integer = &H100
        Const WM_SYSKEYDOWN As Integer = &H104
        ' WM_SYSKEYDOWN records whether Alt was down when the message was sent.
        If message.Msg = WM_SYSKEYDOWN AndAlso (message.LParam.ToInt64() And &H20000000L) <> 0 Then
            keyData = keyData Or Keys.Alt
        End If
        If (message.Msg <> WM_KEYDOWN AndAlso message.Msg <> WM_SYSKEYDOWN) OrElse
            keyData <> (Keys.Alt Or Keys.Enter) Then Return False

        If (message.LParam.ToInt64() And &H40000000L) = 0 Then ToggleFullscreen()
        Return True
    End Function

    Private Sub UpdateWideLayout(Optional restore As Boolean = False, Optional redrawBoard As Boolean = True)
        If fullscreenSurface Is Nothing OrElse fullscreenSurface.AutoScroll Then Return
        Dim extra = Math.Max(0, ClientSize.Width - windowedClientSize.Width)
        Dim expand = Not restore AndAlso Not picStart.Visible AndAlso extra > 0
        If expand = (originalGameplayBounds.Count > 0) Then Return

        fullscreenSurface.Top = (ClientSize.Height - fullscreenSurface.Height) \ 2
        If expand Then
            fullscreenSurface.Width = ClientSize.Width
            fullscreenSurface.Left = 0
            For Each item In New Control() {lblNameTitle, pnlMeter, lblStats, pnlStats, picPortrait,
                    btnEQP, btnEXM, lblInventory, btnFilter, lstInventory, pnlInvFilter, btnOk,
                    chkUseable, chkPotion, chkFood, chkArmor, chkWeapon, chkGlasses, chkAcc, chkMisc,
                    btnAll, btnNone, btnUse, btnDrop, btnLook, btnLft, BtnD, btnU, btnR, btnIns}
                RememberBounds(item)
                item.Left += extra
            Next

            RememberBounds(picBoard)
            RememberBounds(lstLog)
            lstLog.IntegralHeight = False
            view_width = Math.Max(1, (lstLog.Right + extra - picBoard.Left) \ getTileSize())
            picBoard.Width = view_width * getTileSize()
            lstLog.SetBounds(picBoard.Left, lstLog.Top, picBoard.Width, SidebarBottom() - logFramePadding - lstLog.Top)

            Dim growth = picBoard.Width - pnlCombat.Width
            RememberBounds(pnlCombat)
            pnlCombat.Left = picBoard.Left
            pnlCombat.Width = picBoard.Width
            RememberBounds(lblCombatEvents)
            lblCombatEvents.Width += growth
            For Each item In New Control() {lblPName, lblPHealth, lblPHealtDiff, Label18}
                RememberBounds(item)
                item.Left += growth
            Next
            RememberBounds(lblTurn)
            lblTurn.Left += growth \ 2
            Dim actions = New Control() {btnATK, btnSpec, btnMG, btnWait, btnRUN}
            For index = 0 To actions.Length - 1
                Dim item = actions(index)
                RememberBounds(item)
                item.Left = picBoard.Left + (picBoard.Width * (2 * index + 1) \ 10) - item.Width \ 2
            Next
        Else
            lstLog.IntegralHeight = True
            For Each entry In originalGameplayBounds
                entry.Key.Bounds = entry.Value
            Next
            originalGameplayBounds.Clear()
            view_width = 0
            fullscreenSurface.Width = windowedClientSize.Width
            fullscreenSurface.Left = extra \ 2
        End If
        ReDim viewArray(getViewHeight(), getViewWidth())
        If redrawBoard AndAlso currFloor IsNot Nothing AndAlso currFloor.mBoard IsNot Nothing AndAlso Not picStart.Visible Then
            zoom()
            drawBoardView()
        End If
    End Sub

    Private Sub RememberBounds(item As Control)
        originalGameplayBounds.Add(item, item.Bounds)
    End Sub

    Private Sub ToggleFullscreen()
        Dim focused = ActiveControl
        Dim menuFrame = Me.Controls("GameMenuFrame")
        Dim gameControls = GameplaySurface.Controls.Cast(Of Control)().Where(Function(control) control IsNot menuFrame).ToArray()
        changingFullscreen = True
        SuspendLayout()
        Try
            If fullscreenSurface Is Nothing Then
                Dim monitorBounds = Screen.FromControl(Me).Bounds
                windowedBounds = Me.Bounds
                windowedClientSize = ClientSize
                windowedBorder = FormBorderStyle
                windowedScreenSize = screenSize
                fullscreenSurface = New Panel With {.Name = "FullscreenGameSurface", .BackColor = BackColor}
                AddHandler fullscreenSurface.Paint, AddressOf PaintGameRegions
                fullscreenSurface.Size = windowedClientSize
                fullscreenSurface.Controls.AddRange(gameControls)
                Me.Controls.Add(fullscreenSurface)
                FormBorderStyle = FormBorderStyle.None
                Bounds = monitorBounds

                ' Center the current UI. If the monitor is smaller, keep the
                ' whole layout reachable using scrollbars instead of clipping it.
                Dim viewportSize As New Size(Math.Min(ClientSize.Width, windowedClientSize.Width),
                                             Math.Min(ClientSize.Height, windowedClientSize.Height))
                fullscreenSurface.Bounds = New Rectangle((ClientSize.Width - viewportSize.Width) \ 2,
                                                         (ClientSize.Height - viewportSize.Height) \ 2,
                                                         viewportSize.Width, viewportSize.Height)
                If viewportSize <> windowedClientSize Then
                    fullscreenSurface.AutoScroll = True
                    fullscreenSurface.AutoScrollMinSize = windowedClientSize
                End If
                UpdateWideLayout()
            Else
                UpdateWideLayout(True)
                Dim surface = fullscreenSurface
                fullscreenSurface = Nothing
                surface.AutoScrollPosition = Point.Empty
                Me.Controls.AddRange(gameControls)
                Me.Controls.Remove(surface)
                surface.Dispose()
                FormBorderStyle = windowedBorder
                Bounds = windowedBounds
                If screenSize <> windowedScreenSize Then Game_Resize()
            End If
        Finally
            changingFullscreen = False
            ResumeLayout()
        End Try
        ' Changing the border recreates the native window and may reorder its children.
        For index As Integer = 0 To gameControls.Length - 1
            GameplaySurface.Controls.SetChildIndex(gameControls(index), index)
        Next
        If menuFrame IsNot Nothing Then menuFrame.BringToFront()
        If focused IsNot Nothing AndAlso focused.CanFocus Then focused.Focus()
    End Sub

    ' Run before child controls handle the keystroke, but only for this menu.
    Private Class MenuShortcuts
        Implements IMessageFilter

        Private ReadOnly gameWindow As Game
        Private ReadOnly frame As Panel
        Private ReadOnly menu As Form
        Private ReadOnly closeKey As Keys

        Public Sub New(gameWindow As Game, frame As Panel, menu As Form, closeKey As Keys)
            Me.gameWindow = gameWindow
            Me.frame = frame
            Me.menu = menu
            Me.closeKey = closeKey
        End Sub

        Public Function PreFilterMessage(ByRef message As Message) As Boolean Implements IMessageFilter.PreFilterMessage
            Const WM_KEYDOWN As Integer = &H100
            Const WM_SYSKEYDOWN As Integer = &H104
            If message.Msg <> WM_KEYDOWN AndAlso message.Msg <> WM_SYSKEYDOWN Then Return False

            Dim source = Control.FromChildHandle(message.HWnd)
            Dim target = source
            While target IsNot Nothing AndAlso target IsNot frame
                target = target.Parent
            End While
            If target Is Nothing Then Return False

            Dim keyData = CType(message.WParam.ToInt32(), Keys) Or Control.ModifierKeys
            If gameWindow.HandleFullscreenShortcut(message, keyData) Then Return True
            If message.Msg <> WM_KEYDOWN OrElse closeKey = Keys.None OrElse keyData <> closeKey Then Return False

            ' Binding fields capture the shortcut itself. Keep editing keys such as
            ' Backspace and letters available in other menus' text fields.
            If TypeOf source Is TextBoxBase AndAlso
                (TypeOf menu Is Global.DungeonDepths.Controls OrElse closeKey <> Keys.Escape) Then Return False
            Dim combo = TryCast(source, ComboBox)
            If combo IsNot Nothing AndAlso (combo.DroppedDown OrElse
                (combo.DropDownStyle <> ComboBoxStyle.DropDownList AndAlso closeKey <> Keys.Escape)) Then Return False

            If (message.LParam.ToInt64() And &H40000000L) = 0 Then menu.Close()
            Return True
        End Function
    End Class

    ' Wait for UI input without polling. The caller resumes after the embedded menu closes.
    <DllImport("user32.dll")>
    Private Shared Function WaitMessage() As Boolean
    End Function

    Friend Sub ShowGameMenu(menu As Form)
        If openMenu IsNot Nothing Then Throw New InvalidOperationException("A game menu is already open.")

        Dim previousFocus = ActiveControl
        Dim background = GameplaySurface.Controls.Cast(Of Control)().Where(Function(c) c.Enabled).ToArray()
        Dim finished As Boolean
        Using frame As New Panel With {.Name = "GameMenuFrame", .Visible = False, .BackColor = panelFill, .ForeColor = textInk, .BorderStyle = BorderStyle.FixedSingle}
            Dim title As New Label With {.Dock = DockStyle.Top, .Height = 32, .TextAlign = ContentAlignment.MiddleLeft, .ForeColor = accentInk, .Padding = New Padding(6, 0, 0, 0)}
            Dim closeButton As New Button With {.Text = "Close", .Dock = DockStyle.Right, .Width = 72, .FlatStyle = FlatStyle.Flat}
            Dim body As New Panel With {.Dock = DockStyle.Fill}
            Dim footer As New FlowLayoutPanel With {.Dock = DockStyle.Bottom, .FlowDirection = FlowDirection.RightToLeft, .WrapContents = False, .Height = 0, .Visible = False}
            StyleButton(closeButton)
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
                    Dim desiredHeight = menu.Height + title.Height + footer.Height + 2
                    If width < menu.Width + 2 Then desiredHeight += SystemInformation.HorizontalScrollBarHeight
                    Dim height = Math.Min(available.Height, desiredHeight)
                    If height < desiredHeight Then
                        width = Math.Min(available.Width, width + SystemInformation.VerticalScrollBarWidth)
                    End If
                    frame.SetBounds((available.Width - width) \ 2, (available.Height - height) \ 2, width, height)
                End Sub
            Dim shortcuts As New MenuShortcuts(Me, frame, menu, closeMenuKey)
            openMenu = menu
            Try
                Application.AddMessageFilter(shortcuts)
                For Each control In background
                    control.Enabled = False
                Next
                menu.TopLevel = False
                menu.FormBorderStyle = FormBorderStyle.None
                body.Controls.Add(menu)
                ' The form can resize and paint its children during Load.
                ' Keep the frame hidden until the final layout is ready.
                fit(Me, EventArgs.Empty)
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
                    StyleButton(cancel)
                    StyleButton(save)
                    AddHandler cancel.Click, Sub() menu.Close()
                    footer.Height = save.Height + save.Margin.Vertical
                    footer.Controls.Add(cancel)
                    footer.Controls.Add(save)
                    footer.Visible = True
                End If

                AddHandler Me.ClientSizeChanged, fit
                AddHandler menu.SizeChanged, fit
                fit(Me, EventArgs.Empty)
                body.AutoScroll = True
                frame.Show()
                body.AutoScrollPosition = Point.Empty
                menu.Select()
                frame.Refresh()
                Do While Not finished AndAlso Not Me.IsDisposed AndAlso Not menu.IsDisposed
                    Application.DoEvents()
                    If Not finished AndAlso Not Me.IsDisposed AndAlso Not menu.IsDisposed Then WaitMessage()
                Loop
            Finally
                Application.RemoveMessageFilter(shortcuts)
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
