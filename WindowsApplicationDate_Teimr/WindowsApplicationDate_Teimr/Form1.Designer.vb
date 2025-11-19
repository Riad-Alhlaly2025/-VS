<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.ToolStripLabel1 = New System.Windows.Forms.ToolStripLabel()
        Me.ToolStripDropDownButton1 = New System.Windows.Forms.ToolStripDropDownButton()
        Me.ClockToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TimeMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.DateMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.NowMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.HourMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.MinuteMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.SecondMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.MonthMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.YearMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.WeekdayMenu = New System.Windows.Forms.ToolStripMenuItem()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.ToolStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Location = New System.Drawing.Point(82, 128)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(141, 42)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Label1"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'ToolStrip1
        '
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripLabel1, Me.ToolStripDropDownButton1})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(330, 25)
        Me.ToolStrip1.TabIndex = 2
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'ToolStripLabel1
        '
        Me.ToolStripLabel1.Name = "ToolStripLabel1"
        Me.ToolStripLabel1.Size = New System.Drawing.Size(87, 22)
        Me.ToolStripLabel1.Text = "ToolStripLabel1"
        '
        'ToolStripDropDownButton1
        '
        Me.ToolStripDropDownButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image
        Me.ToolStripDropDownButton1.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ClockToolStripMenuItem})
        Me.ToolStripDropDownButton1.Image = CType(resources.GetObject("ToolStripDropDownButton1.Image"), System.Drawing.Image)
        Me.ToolStripDropDownButton1.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.ToolStripDropDownButton1.Name = "ToolStripDropDownButton1"
        Me.ToolStripDropDownButton1.Size = New System.Drawing.Size(29, 22)
        Me.ToolStripDropDownButton1.Text = "ToolStripDropDownButton1"
        '
        'ClockToolStripMenuItem
        '
        Me.ClockToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.TimeMenu, Me.DateMenu, Me.NowMenu, Me.HourMenu, Me.MinuteMenu, Me.SecondMenu, Me.MonthMenu, Me.YearMenu, Me.WeekdayMenu})
        Me.ClockToolStripMenuItem.Name = "ClockToolStripMenuItem"
        Me.ClockToolStripMenuItem.Size = New System.Drawing.Size(152, 22)
        Me.ClockToolStripMenuItem.Text = "Clock"
        '
        'TimeMenu
        '
        Me.TimeMenu.Name = "TimeMenu"
        Me.TimeMenu.Size = New System.Drawing.Size(152, 22)
        Me.TimeMenu.Text = "Time"
        '
        'DateMenu
        '
        Me.DateMenu.Name = "DateMenu"
        Me.DateMenu.Size = New System.Drawing.Size(152, 22)
        Me.DateMenu.Text = "Date"
        '
        'NowMenu
        '
        Me.NowMenu.Name = "NowMenu"
        Me.NowMenu.Size = New System.Drawing.Size(152, 22)
        Me.NowMenu.Text = "Now"
        '
        'HourMenu
        '
        Me.HourMenu.Name = "HourMenu"
        Me.HourMenu.Size = New System.Drawing.Size(152, 22)
        Me.HourMenu.Text = "Hour"
        '
        'MinuteMenu
        '
        Me.MinuteMenu.Name = "MinuteMenu"
        Me.MinuteMenu.Size = New System.Drawing.Size(152, 22)
        Me.MinuteMenu.Text = "Minute"
        '
        'SecondMenu
        '
        Me.SecondMenu.Name = "SecondMenu"
        Me.SecondMenu.Size = New System.Drawing.Size(152, 22)
        Me.SecondMenu.Text = "Second"
        '
        'MonthMenu
        '
        Me.MonthMenu.Name = "MonthMenu"
        Me.MonthMenu.Size = New System.Drawing.Size(152, 22)
        Me.MonthMenu.Text = "Month"
        '
        'YearMenu
        '
        Me.YearMenu.Name = "YearMenu"
        Me.YearMenu.Size = New System.Drawing.Size(152, 22)
        Me.YearMenu.Text = "Year"
        '
        'WeekdayMenu
        '
        Me.WeekdayMenu.Name = "WeekdayMenu"
        Me.WeekdayMenu.Size = New System.Drawing.Size(152, 22)
        Me.WeekdayMenu.Text = "Weekday"
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 1000
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(330, 261)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As Label
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents ToolStripLabel1 As ToolStripLabel
    Friend WithEvents ToolStripDropDownButton1 As ToolStripDropDownButton
    Friend WithEvents ClockToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents TimeMenu As ToolStripMenuItem
    Friend WithEvents DateMenu As ToolStripMenuItem
    Friend WithEvents NowMenu As ToolStripMenuItem
    Friend WithEvents HourMenu As ToolStripMenuItem
    Friend WithEvents MinuteMenu As ToolStripMenuItem
    Friend WithEvents SecondMenu As ToolStripMenuItem
    Friend WithEvents MonthMenu As ToolStripMenuItem
    Friend WithEvents YearMenu As ToolStripMenuItem
    Friend WithEvents WeekdayMenu As ToolStripMenuItem
    Friend WithEvents Timer1 As Timer
End Class
