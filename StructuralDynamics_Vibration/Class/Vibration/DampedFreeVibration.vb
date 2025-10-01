Imports NPlot
Imports System.ComponentModel
Public Class DampedFreeVibration
    Implements IGraphDrawable
    Private minfoText As String
    Private mTimePeriod As Double
    Private mInitialDisplacement As Double
    Private mInitialVelocity As Double
    Private mShowGrid As Boolean
    Private mFillCurve As Boolean
    Private mt As Double
    Private mzeta As Double
    Public Sub New()

    End Sub
    Public Sub New(ByVal TP As Double, uo As Double, vo As Double,
                   zeta As Double, t As Integer)
        mTimePeriod = TP
        mInitialDisplacement = uo
        mInitialVelocity = vo
        mzeta = zeta
        mt = t
    End Sub

    <Description("Damping Ratio(Zeta)"), Category("Damped Free Vibration")>
    Public Property zeta As Double
        Get
            Return mzeta
        End Get
        Set(value As Double)
            mzeta = value
        End Set
    End Property
    <Description("Show Grid"), Category("Damped Free Vibration"), DefaultValue(False)>
    Public Property showGrid As Boolean
        Get
            Return mShowGrid
        End Get
        Set(value As Boolean)
            mShowGrid = value
        End Set
    End Property
    <Description("Fill Curve"), Category("Damped Free Vibration"), DefaultValue(False), [ReadOnly](True)>
    Public Property FillCurve As Boolean
        Get
            Return mFillCurve
        End Get
        Set(value As Boolean)
            mFillCurve = value
        End Set
    End Property

    Public ReadOnly Property infoText As String
        Get
            minfoText = ""
            minfoText += "Damped Free Vibration"
            minfoText += "By: Sanjog Shakya"
            Return minfoText
        End Get
    End Property
    <Description("Time Period"), Category("Damped Free Vibration")>
    Public Property TP As Double
        Get
            Return mTimePeriod
        End Get
        Set(value As Double)
            mTimePeriod = value
        End Set
    End Property
    <Description("Initial Displacement(uo)"), Category("Damped Free Vibration")>
    Public Property uo As Double
        Get
            Return mInitialDisplacement
        End Get
        Set(value As Double)
            mInitialDisplacement = value
        End Set
    End Property
    <Description("Initial Velocity(vo)"), Category("Damped Free Vibration")>
    Public Property vo As Double
        Get
            Return mInitialVelocity
        End Get
        Set(value As Double)
            mInitialVelocity = value
        End Set
    End Property
    <Description("Time"), Category("Damped Free Vibration")>
    Public Property t As Double
        Get
            Return mt
        End Get
        Set(value As Double)

            mt = value
        End Set
    End Property
    Public Sub DrawGraph(plot2d As NPlot.Windows.PlotSurface2D, Optional ByVal dgv As DataGridView = Nothing) Implements IGraphDrawable.DrawGraph
        plot2d.Clear()
        Try
            Dim dtdamped As New DataTable("Undamped")
            dtdamped.Columns.Add("Sn")
            dtdamped.Columns.Add("t")
            dtdamped.Columns.Add("u(t)")
            'dtdamped.Columns.Add("eq1")
            'dtdamped.Columns.Add("eq2")
            'dtdamped.Columns.Add("eq3")
            Dim time(mt) As Double
            Dim ut(mt) As Double
            Dim Wn As Double = (2 * Math.PI) / TP
            Dim Wd As Double = Wn * Math.Sqrt(1 - zeta ^ 2)
            Dim eq1, eq2, eq3 As Double
            For i = 0 To t
                time(i) = i
                eq1 = Math.Exp(-zeta * Wn * i)
                eq2 = uo * Math.Cos(Wd)
                eq3 = ((vo + uo * zeta * Wn) / Wd) * Math.Sin(Wd * i)
                ut(i) = eq1 * (eq2 + eq3)
                dtdamped.Rows.Add()
                dtdamped.Rows(i)("Sn") = i + 1
                dtdamped.Rows(i)("t") = i
                dtdamped.Rows(i)("u(t)") = Math.Round(ut(i), 3)
                'dtdamped.Rows(i)("eq1") = eq1
                'dtdamped.Rows(i)("eq2") = eq2
                'dtdamped.Rows(i)("eq3") = eq3

            Next
            Dim lp As LinePlot = New LinePlot()
            lp.OrdinateData = ut
            lp.AbscissaData = time
            Dim linepen As Pen = New Pen(Color.DarkBlue, 3)
            lp.Pen = linepen
            plot2d.Add(lp)
            lp.Label = "Damped Free Response"

            If mFillCurve Then
                Dim bottom As LinePlot = New LinePlot
                Dim bottompen As Pen = New Pen(Color.Tomato, 3)
                bottom.Pen = bottompen
                'Equation of straight line
                Dim x(mt) As Double
                Dim y(mt) As Double
                For i = 0 To t
                    x(i) = i
                    y(i) = 0.0F
                Next
                bottom.OrdinateData = y
                bottom.AbscissaData = x

                Dim fr As FilledRegion = New FilledRegion(lp, bottom)
                fr.RectangleBrush = New RectangleBrushes.Vertical(Color.FromArgb(255, 255, 240), Color.FromArgb(240, 250, 255))
                plot2d.Add(fr)
            End If
            If mShowGrid Then
                plot2d.Add(New Grid())
            End If

            plot2d.Title = "Damping(ζ)=" & zeta * 100 & "% ,T =" & TP & " , uo=" & uo & ", vo=" & vo
            plot2d.XAxis1.Label = "Time,t"
            plot2d.YAxis1.Label = "Displacement(u(t))"

            Dim legend As New Legend
            legend.AttachTo(NPlot.PlotSurface2D.XAxisPosition.Top, NPlot.PlotSurface2D.YAxisPosition.Right)
            legend.VerticalEdgePlacement = Legend.Placement.Inside
            legend.HorizontalEdgePlacement = Legend.Placement.Inside
            legend.YOffset = 8
            plot2d.Legend = legend
            plot2d.LegendZOrder = 1

            plot2d.Add(New HorizontalLine(0.0, Color.DarkBlue))
            plot2d.AddInteraction(New Windows.PlotSurface2D.Interactions.HorizontalDrag)
            plot2d.AddInteraction(New Windows.PlotSurface2D.Interactions.VerticalDrag)
            plot2d.AddInteraction(New Windows.PlotSurface2D.Interactions.AxisDrag(True))

            plot2d.XAxis1.Color = Color.Black
            plot2d.YAxis1.Color = Color.Black

            plot2d.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            plot2d.Refresh()

            If dtdamped.Rows.Count > 0 Then
                If dgv IsNot Nothing Then
                    dgv.DataSource = dtdamped
                End If

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try


    End Sub
End Class
