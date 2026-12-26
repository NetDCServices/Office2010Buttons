Option Strict On
Option Explicit On
Option Infer On

Imports System.ComponentModel
Imports System.ComponentModel.Design
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Net.Mime.MediaTypeNames
Imports System.Windows.Forms
Imports System.Windows.Forms.Design
Imports Microsoft.Win32

Namespace ManiX

    Public Enum Theme
        MSOffice2010_BLUE = 1
        MSOffice2010_WHITE = 2
        MSOffice2010_RED = 3
        MSOffice2010_Green = 4
        MSOffice2010_Pink = 5
        MSOffice2010_Yellow = 6
        MSOffice2010_Publisher = 7
        ''' <summary>رنگ Accent ویندوز 10 و 11</summary>
        Windows_Accent = 8
    End Enum

    <Designer(GetType(OfficeButtonDesigner))>
    <DesignerCategory("Code")>
    Public Class OfficeButton
        Inherits Button

        Private Const CornerDiameter As Single = 6.0F

        Private _theme As Theme = Theme.MSOffice2010_BLUE
        Private _colorTable As Colortable = Colortable.Office2010Blue

        Private _modernMode As Boolean
        Private _isHover As Boolean
        Private _isMouseDown As Boolean
        Private _isKeyDown As Boolean

        Public Sub New()
            SetStyle(ControlStyles.UserPaint Or
                     ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.OptimizedDoubleBuffer Or
                     ControlStyles.ResizeRedraw Or
                     ControlStyles.SupportsTransparentBackColor, True)
        End Sub

#Region "Properties"

        ' اندازه پیش‌فرض هنگام قرار گرفتن روی فرم (عرض، ارتفاع)
        Protected Overrides ReadOnly Property DefaultSize As Size
            Get
                Return New Size(170, 50)
            End Get
        End Property

        <Category("Appearance"), DefaultValue(Theme.MSOffice2010_BLUE)>
        Public Property Theme As Theme
            Get
                Return _theme
            End Get
            Set(value As Theme)
                _theme = value
                _colorTable = CreateColorTable(value)
                Invalidate()
            End Set
        End Property

        <Category("Appearance"), DisplayName("Modern Mode"), DefaultValue(False),
         Description("هاور و کلیک با درجه‌های تیره‌تر رنگ اصلی")>
        Public Property ModernMode As Boolean
            Get
                Return _modernMode
            End Get
            Set(value As Boolean)
                _modernMode = value
                Invalidate()
            End Set
        End Property

        <Browsable(False), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
        Public Property ColorTable As Colortable
            Get
                Return _colorTable
            End Get
            Set(value As Colortable)
                _colorTable = If(value, CreateColorTable(_theme))
                Invalidate()
            End Set
        End Property

        Private Shared Function CreateColorTable(theme As Theme) As Colortable
            Select Case theme
                Case Theme.MSOffice2010_Green : Return Colortable.Office2010Green
                Case Theme.MSOffice2010_RED : Return Colortable.Office2010Red
                Case Theme.MSOffice2010_Pink : Return Colortable.Office2010Pink
                Case Theme.MSOffice2010_Yellow : Return Colortable.Office2010Yellow
                Case Theme.MSOffice2010_WHITE : Return Colortable.Office2010White
                Case Theme.MSOffice2010_Publisher : Return Colortable.Office2010Publisher
                Case Theme.Windows_Accent : Return CreateAccentColorTable()
                Case Else : Return Colortable.Office2010Blue
            End Select
        End Function

#End Region

#Region "Windows accent color"

        Private Shared Function CreateAccentColorTable() As Colortable
            Dim accent = ReadWindowsAccentColor()
            ' ویندوز قدیمی‌تر یا خطا در خواندن: تم آبی
            If accent.IsEmpty Then Return Colortable.Office2010Blue
            Return Colortable.FromAccent(accent)
        End Function

        ''' <summary>فقط خواندن از رجیستری؛ دسترسی ادمین لازم نیست.</summary>
        Private Shared Function ReadWindowsAccentColor() As Color
            Try
                ' این مقدار فقط در ویندوز 10 به بالا وجود دارد (و به manifest وابسته نیست)
                Dim major = Registry.GetValue("HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion",
                                              "CurrentMajorVersionNumber", Nothing)
                If Not TypeOf major Is Integer OrElse DirectCast(major, Integer) < 10 Then Return Color.Empty

                Dim value = Registry.GetValue("HKEY_CURRENT_USER\Software\Microsoft\Windows\DWM",
                                              "AccentColor", Nothing)
                If Not TypeOf value Is Integer Then Return Color.Empty

                ' ترتیب بایت‌ها در رجیستری: ABGR
                Dim abgr = DirectCast(value, Integer)
                Return Color.FromArgb(abgr And &HFF, (abgr >> 8) And &HFF, (abgr >> 16) And &HFF)
            Catch ex As Exception When TypeOf ex Is Security.SecurityException OrElse
                                       TypeOf ex Is IO.IOException OrElse
                                       TypeOf ex Is UnauthorizedAccessException
                Return Color.Empty
            End Try
        End Function

        Protected Overrides Sub OnHandleCreated(e As EventArgs)
            MyBase.OnHandleCreated(e)
            AddHandler SystemEvents.UserPreferenceChanged, AddressOf OnUserPreferenceChanged
            RefreshAccentColor()
        End Sub

        Protected Overrides Sub OnHandleDestroyed(e As EventArgs)
            ' رویداد Shared است؛ بدون حذف، دکمه در حافظه می‌ماند
            RemoveHandler SystemEvents.UserPreferenceChanged, AddressOf OnUserPreferenceChanged
            MyBase.OnHandleDestroyed(e)
        End Sub

        Private Sub OnUserPreferenceChanged(sender As Object, e As UserPreferenceChangedEventArgs)
            If IsDisposed OrElse Not IsHandleCreated Then Return

            If InvokeRequired Then
                BeginInvoke(New MethodInvoker(AddressOf RefreshAccentColor))
            Else
                RefreshAccentColor()
            End If
        End Sub

        Private Sub RefreshAccentColor()
            If _theme <> Theme.Windows_Accent Then Return
            _colorTable = CreateAccentColorTable()
            Invalidate()
        End Sub

#End Region

#Region "Mouse / Keyboard state"

        Protected Overrides Sub OnMouseEnter(e As EventArgs)
            MyBase.OnMouseEnter(e)
            _isHover = True
            Invalidate()
        End Sub

        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            MyBase.OnMouseLeave(e)
            _isHover = False
            Invalidate()
        End Sub

        Protected Overrides Sub OnMouseDown(mevent As MouseEventArgs)
            MyBase.OnMouseDown(mevent)
            If mevent.Button = MouseButtons.Left Then
                _isMouseDown = True
                Invalidate()
            End If
        End Sub

        Protected Overrides Sub OnMouseUp(mevent As MouseEventArgs)
            MyBase.OnMouseUp(mevent)
            If mevent.Button = MouseButtons.Left Then
                _isMouseDown = False
                Invalidate()
            End If
        End Sub

        Protected Overrides Sub OnMouseMove(mevent As MouseEventArgs)
            MyBase.OnMouseMove(mevent)
            Dim inside = ClientRectangle.Contains(mevent.Location)
            If inside <> _isHover Then
                _isHover = inside
                Invalidate()
            End If
        End Sub

        Protected Overrides Sub OnKeyDown(kevent As KeyEventArgs)
            MyBase.OnKeyDown(kevent)
            If kevent.KeyCode = Keys.Space Then
                _isKeyDown = True
                Invalidate()
            End If
        End Sub

        Protected Overrides Sub OnKeyUp(kevent As KeyEventArgs)
            MyBase.OnKeyUp(kevent)
            If kevent.KeyCode = Keys.Space Then
                _isKeyDown = False
                Invalidate()
            End If
        End Sub

        Protected Overrides Sub OnLostFocus(e As EventArgs)
            MyBase.OnLostFocus(e)
            _isKeyDown = False
            _isMouseDown = False
            Invalidate()
        End Sub

        Protected Overrides Sub OnEnabledChanged(e As EventArgs)
            MyBase.OnEnabledChanged(e)
            _isHover = False
            _isKeyDown = False
            _isMouseDown = False
            Invalidate()
        End Sub

#End Region

#Region "Painting"

        Protected Overrides Sub OnPaint(pevent As PaintEventArgs)
            Dim g = pevent.Graphics
            ButtonRenderer.DrawParentBackground(g, ClientRectangle, Me)
            If Width < 8 OrElse Height < 8 Then Return

            g.SmoothingMode = SmoothingMode.AntiAlias
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit

            Dim t = _colorTable
            Dim c1 = t.ButtonNormalColor1
            Dim c2 = t.ButtonNormalColor2
            Dim c3 = t.ButtonNormalColor3
            Dim c4 = t.ButtonNormalColor4
            Dim foreground = t.TextColor

            If Not Enabled Then
                c1 = ToGray(c1)
                c2 = ToGray(c2)
                c3 = ToGray(c3)
                c4 = ToGray(c4)
                foreground = If(c4.GetBrightness() > 0.75F, Color.Gray, Color.Gainsboro)
            ElseIf _isKeyDown OrElse (_isMouseDown AndAlso _isHover) Then
                If _modernMode Then
                    c1 = Colortable.Shade(c1, -0.3F)
                    c2 = Colortable.Shade(c2, -0.3F)
                    c3 = Colortable.Shade(c3, -0.3F)
                    c4 = Colortable.Shade(c4, -0.3F)
                Else
                    c1 = t.ButtonSelectedColor1
                    c2 = t.ButtonSelectedColor2
                    c3 = t.ButtonSelectedColor3
                    c4 = t.ButtonSelectedColor4
                    foreground = t.SelectedTextColor
                End If
            ElseIf _isHover Then
                If _modernMode Then
                    c1 = Colortable.Shade(c1, -0.15F)
                    c2 = Colortable.Shade(c2, -0.15F)
                    c3 = Colortable.Shade(c3, -0.15F)
                    c4 = Colortable.Shade(c4, -0.15F)
                Else
                    c1 = t.ButtonMouseOverColor1
                    c2 = t.ButtonMouseOverColor2
                    c3 = t.ButtonMouseOverColor3
                    c4 = t.ButtonMouseOverColor4
                    foreground = t.HoverTextColor
                End If
            End If

            PaintBackground2010(g, c1, c2, c3, c4)

            If Focused AndAlso ShowFocusCues Then
                ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(ClientRectangle, -4, -4))
            End If

            PaintImageAndText(g, foreground)
        End Sub

        Private Sub PaintBackground2010(g As Graphics, c1 As Color, c2 As Color, c3 As Color, c4 As Color)
            Dim r = ClientRectangle
            Dim upper As New RectangleF(r.Left, r.Top, r.Width, r.Height)
            Dim lower As New RectangleF(r.Left, r.Top + (r.Height \ 2) - 1, r.Width, r.Height)

            Using path = CreateRoundedPath(r)
                ' نیمه بالا: گرادیان خطی
                Using brush As New LinearGradientBrush(upper, c4, c3, 90.0F, True)
                    brush.Blend = New Blend With {
                        .Positions = New Single() {0.0F, 0.18F, 0.35F, 1.0F},
                        .Factors = New Single() {0.0F, 0.4F, 0.9F, 1.0F}}
                    g.FillPath(brush, path)
                End Using

                ' نیمه پایین: درخشش شعاعی
                Using ellipse As New GraphicsPath()
                    ellipse.AddEllipse(lower)
                    Using brush As New PathGradientBrush(ellipse)
                        brush.WrapMode = WrapMode.Clamp
                        brush.CenterPoint = New PointF(lower.Left + lower.Width / 2, lower.Bottom)
                        brush.CenterColor = c4
                        brush.SurroundColors = New Color() {c3}
                        brush.Blend = New Blend With {
                            .Positions = New Single() {0.0F, 0.15F, 0.4F, 1.0F},
                            .Factors = New Single() {0.0F, 0.3F, 1.0F, 1.0F}}
                        g.FillPath(brush, path)
                    End Using
                End Using

                Using pen As New Pen(c1)
                    g.DrawPath(pen, path)
                End Using
            End Using

            Using path = CreateRoundedPath(Rectangle.Inflate(r, -1, -1)),
                  pen As New Pen(c2)
                g.DrawPath(pen, path)
            End Using

            Using path = CreateRoundedPath(Rectangle.Inflate(r, -2, -2)),
                  pen As New Pen(Color.FromArgb(50, c2))
                g.DrawPath(pen, path)
            End Using
        End Sub

        Private Sub PaintImageAndText(g As Graphics, foreground As Color)
            If Image IsNot Nothing Then
                Dim imageBounds = AlignRectangle(Image.Size, Rectangle.Inflate(ClientRectangle, -4, -4),
                                                 RtlTranslateContent(ImageAlign))
                If Enabled Then
                    g.DrawImage(Image, imageBounds)
                Else
                    ControlPaint.DrawImageDisabled(g, Image, imageBounds.X, imageBounds.Y, BackColor)
                End If
            End If

            Using format As New StringFormat(), brush As New SolidBrush(foreground)
                Select Case TextAlign
                    Case ContentAlignment.TopLeft, ContentAlignment.MiddleLeft, ContentAlignment.BottomLeft
                        format.Alignment = StringAlignment.Near
                    Case ContentAlignment.TopRight, ContentAlignment.MiddleRight, ContentAlignment.BottomRight
                        format.Alignment = StringAlignment.Far
                    Case Else
                        format.Alignment = StringAlignment.Center
                End Select

                Select Case TextAlign
                    Case ContentAlignment.TopLeft, ContentAlignment.TopCenter, ContentAlignment.TopRight
                        format.LineAlignment = StringAlignment.Near
                    Case ContentAlignment.BottomLeft, ContentAlignment.BottomCenter, ContentAlignment.BottomRight
                        format.LineAlignment = StringAlignment.Far
                    Case Else
                        format.LineAlignment = StringAlignment.Center
                End Select

                If Not UseMnemonic Then
                    format.HotkeyPrefix = System.Drawing.Text.HotkeyPrefix.None
                ElseIf ShowKeyboardCues Then
                    format.HotkeyPrefix = System.Drawing.Text.HotkeyPrefix.Show
                Else
                    format.HotkeyPrefix = System.Drawing.Text.HotkeyPrefix.Hide
                End If

                If RightToLeft = RightToLeft.Yes Then
                    format.FormatFlags = format.FormatFlags Or StringFormatFlags.DirectionRightToLeft
                End If

                g.DrawString(Text, Font, brush, ClientRectangle, format)
            End Using
        End Sub

#End Region

#Region "Helpers"

        Private Shared Function ToGray(c As Color) As Color
            Dim v = CInt(c.GetBrightness() * 255)
            Return Color.FromArgb(v, v, v)
        End Function

        Private Shared Function AlignRectangle(size As Size, area As Rectangle, align As ContentAlignment) As Rectangle
            Dim x = area.Left + (area.Width - size.Width) \ 2
            Dim y = area.Top + (area.Height - size.Height) \ 2

            Select Case align
                Case ContentAlignment.TopLeft, ContentAlignment.MiddleLeft, ContentAlignment.BottomLeft
                    x = area.Left
                Case ContentAlignment.TopRight, ContentAlignment.MiddleRight, ContentAlignment.BottomRight
                    x = area.Right - size.Width
            End Select

            Select Case align
                Case ContentAlignment.TopLeft, ContentAlignment.TopCenter, ContentAlignment.TopRight
                    y = area.Top
                Case ContentAlignment.BottomLeft, ContentAlignment.BottomCenter, ContentAlignment.BottomRight
                    y = area.Bottom - size.Height
            End Select

            Return New Rectangle(x, y, size.Width, size.Height)
        End Function

        Private Shared Function CreateRoundedPath(r As Rectangle) As GraphicsPath
            Const d As Single = CornerDiameter
            Dim path As New GraphicsPath()
            path.AddArc(r.X, r.Y, d, d, 180, 90)
            path.AddArc(r.Right - d, r.Y, d - 1, d, 270, 90)
            path.AddArc(r.Right - d, r.Bottom - d - 1, d - 1, d, 0, 90)
            path.AddArc(r.X, r.Bottom - d - 1, d - 1, d, 90, 90)
            path.CloseFigure()
            Return path
        End Function

#End Region

    End Class

    <TypeConverter(GetType(ExpandableObjectConverter))>
    Public Class Colortable

        Private ReadOnly _name As String = "Custom"

        Public Sub New()
        End Sub

        Private Sub New(name As String, textColor As Color,
                        n1 As Color, n2 As Color, n3 As Color, n4 As Color)
            _name = name
            Me.TextColor = textColor
            ButtonNormalColor1 = n1
            ButtonNormalColor2 = n2
            ButtonNormalColor3 = n3
            ButtonNormalColor4 = n4
        End Sub

        Public Shared ReadOnly Property Office2010Blue As Colortable
            Get
                Return New Colortable("Office2010Blue", Color.White,
                    Color.FromArgb(31, 72, 161), Color.FromArgb(68, 135, 228), Color.FromArgb(41, 97, 181), Color.FromArgb(62, 125, 219))
            End Get
        End Property

        Public Shared ReadOnly Property Office2010Green As Colortable
            Get
                Return New Colortable("Office2010Green", Color.White,
                    Color.FromArgb(42, 126, 43), Color.FromArgb(94, 184, 67), Color.FromArgb(42, 126, 43), Color.FromArgb(94, 184, 67))
            End Get
        End Property

        Public Shared ReadOnly Property Office2010Red As Colortable
            Get
                Return New Colortable("Office2010Red", Color.White,
                    Color.FromArgb(227, 77, 45), Color.FromArgb(245, 148, 64), Color.FromArgb(227, 77, 45), Color.FromArgb(245, 148, 64))
            End Get
        End Property

        Public Shared ReadOnly Property Office2010Pink As Colortable
            Get
                Return New Colortable("Office2010Pink", Color.White,
                    Color.FromArgb(175, 6, 77), Color.FromArgb(222, 52, 119), Color.FromArgb(175, 6, 77), Color.FromArgb(222, 52, 119))
            End Get
        End Property

        Public Shared ReadOnly Property Office2010Yellow As Colortable
            Get
                Return New Colortable("Office2010Yellow", Color.White,
                    Color.FromArgb(252, 161, 8), Color.FromArgb(251, 191, 45), Color.FromArgb(252, 161, 8), Color.FromArgb(251, 191, 45))
            End Get
        End Property

        Public Shared ReadOnly Property Office2010White As Colortable
            Get
                Return New Colortable("Office2010White", Color.Black,
                    Color.FromArgb(154, 154, 154), Color.FromArgb(255, 255, 255), Color.FromArgb(235, 235, 235), Color.FromArgb(255, 255, 255))
            End Get
        End Property

        Public Shared ReadOnly Property Office2010Publisher As Colortable
            Get
                Return New Colortable("Office2010Publisher", Color.White,
                    Color.FromArgb(0, 126, 126), Color.FromArgb(31, 173, 167), Color.FromArgb(0, 126, 126), Color.FromArgb(31, 173, 167))
            End Get
        End Property

        Public Property TextColor As Color = Color.White
        Public Property SelectedTextColor As Color = Color.FromArgb(30, 57, 91)
        Public Property HoverTextColor As Color = Color.FromArgb(30, 57, 91)
        Public Property BorderColor1 As Color = Color.FromArgb(31, 72, 161)
        Public Property BorderColor2 As Color = Color.FromArgb(68, 135, 228)

        Public Property ButtonNormalColor1 As Color = Color.FromArgb(31, 72, 161)
        Public Property ButtonNormalColor2 As Color = Color.FromArgb(68, 135, 228)
        Public Property ButtonNormalColor3 As Color = Color.FromArgb(41, 97, 181)
        Public Property ButtonNormalColor4 As Color = Color.FromArgb(62, 125, 219)

        Public Property ButtonSelectedColor1 As Color = Color.FromArgb(236, 199, 87)
        Public Property ButtonSelectedColor2 As Color = Color.FromArgb(252, 243, 215)
        Public Property ButtonSelectedColor3 As Color = Color.FromArgb(255, 229, 117)
        Public Property ButtonSelectedColor4 As Color = Color.FromArgb(255, 216, 107)

        Public Property ButtonMouseOverColor1 As Color = Color.FromArgb(236, 199, 87)
        Public Property ButtonMouseOverColor2 As Color = Color.FromArgb(252, 243, 215)
        Public Property ButtonMouseOverColor3 As Color = Color.FromArgb(249, 225, 137)
        Public Property ButtonMouseOverColor4 As Color = Color.FromArgb(251, 249, 224)

        Friend Shared Function FromAccent(accent As Color) As Colortable
            Dim light = (0.299 * accent.R + 0.587 * accent.G + 0.114 * accent.B) > 150
            Return New Colortable("WindowsAccent", If(light, Color.Black, Color.White),
                                  Shade(accent, -0.25F), Shade(accent, 0.2F),
                                  Shade(accent, -0.08F), Shade(accent, 0.08F))
        End Function

        ' مقدار مثبت روشن‌تر و مقدار منفی تیره‌تر می‌کند
        Friend Shared Function Shade(c As Color, amount As Single) As Color
            Dim target = If(amount > 0, 255, 0)
            Dim a = Math.Abs(amount)
            Return Color.FromArgb(CInt(c.R + (target - c.R) * a),
                                  CInt(c.G + (target - c.G) * a),
                                  CInt(c.B + (target - c.B) * a))
        End Function

        Public Overrides Function ToString() As String
            Return _name
        End Function

    End Class

#Region "Designer (Smart Tag)"


    ''' <summary>طراح کنترل: پنل Smart Tag را اضافه می‌کند.</summary>
    Public Class OfficeButtonDesigner
        Inherits ControlDesigner

        Private _actionLists As DesignerActionListCollection

        Public Overrides ReadOnly Property ActionLists As DesignerActionListCollection
            Get
                If _actionLists Is Nothing Then
                    _actionLists = New DesignerActionListCollection()
                    _actionLists.Add(New OfficeButtonActionList(Component))
                End If
                Return _actionLists
            End Get
        End Property

    End Class

    Public Class OfficeButtonActionList
        Inherits DesignerActionList

        Public Sub New(component As IComponent)
            MyBase.New(component)
        End Sub

        Public Property Theme As Theme
            Get
                Return DirectCast(Component, OfficeButton).Theme
            End Get
            Set(value As Theme)
                ' از طریق PropertyDescriptor تا Undo و ذخیره در فرم درست کار کند
                TypeDescriptor.GetProperties(Component)("Theme").SetValue(Component, value)
            End Set
        End Property

        Public Property ModernMode As Boolean
            Get
                Return DirectCast(Component, OfficeButton).ModernMode
            End Get
            Set(value As Boolean)
                TypeDescriptor.GetProperties(Component)("ModernMode").SetValue(Component, value)
            End Set
        End Property

        Public Overrides Function GetSortedActionItems() As DesignerActionItemCollection
            Dim items As New DesignerActionItemCollection()
            items.Add(New DesignerActionHeaderItem("Office 2010"))
            items.Add(New DesignerActionPropertyItem("Theme", "Theme:", "Office 2010",
                                                     "تم رنگی دکمه"))
            items.Add(New DesignerActionPropertyItem("ModernMode", "Modern Mode", "Office 2010",
                                                     "هاور و کلیک با رنگ خود تم"))
            Return items
        End Function

    End Class

#End Region

End Namespace
