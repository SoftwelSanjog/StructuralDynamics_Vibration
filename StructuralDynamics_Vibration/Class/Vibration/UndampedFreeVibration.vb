Imports System.ComponentModel
Imports NPlot
Public Class UndampedFreeVibration
    Implements IGraphDrawable
    Private minfoText As String
    Private mTimePeriod As Double
    Private mInitialDisplacement As Double
    Private mInitialVelocity As Double
    Private mShowGrid As Boolean
    Private mFillCurve As Boolean
    Private mt As Double
    Public Sub New()

    End Sub
    Public Sub New(T As Integer, uo As Double, vo As Double, time As Integer)
        mTimePeriod = T
        mInitialDisplacement = uo
        mInitialVelocity = vo
        mt = time
    End Sub
    <Description("Show Grid"), Category("Undamped free Vibration")>
    Public Property showGrid As Boolean
        Get
            Return mShowGrid
        End Get
        Set(value As Boolean)
            mShowGrid = value
        End Set
    End Property
    <Description("Fill Curve"), Category("Undamped free Vibration"), [ReadOnly](True)>
    Public Property FillCurve As Boolean
        Get
            Return mFillCurve
        End Get
        Set(value As Boolean)
            mFillCurve = value
        End Set
    End Property
    <Description("Info Text"), Category("Undamped free Vibration"), [ReadOnly](True)>
    Public ReadOnly Property infoText As String
        Get
            minfoText = ""
            minfoText += "Undamped Free Vibration"
            minfoText += "By: Sanjog Shakya"
            Return minfoText
        End Get
    End Property
    <Description("Time Period"), Category("Undamped free Vibration")>
    Public Property TP As Integer
        Get
            Return mTimePeriod
        End Get
        Set(value As Integer)
            mTimePeriod = value
        End Set
    End Property
    <Description("uo"), Category("Undamped free Vibration")>
    Public Property uo As Double
        Get
            Return mInitialDisplacement
        End Get
        Set(value As Double)
            mInitialDisplacement = value
        End Set
    End Property
    <Description("vo"), Category("Undamped free Vibration")>
    Public Property vo As Double
        Get
            Return mInitialVelocity
        End Get
        Set(value As Double)
            mInitialVelocity = value
        End Set
    End Property
    <Description("t"), Category("Undamped free Vibration")>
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
            Dim dtundamped As New DataTable("Undamped")
            dtundamped.Columns.Add("Sn")
            dtundamped.Columns.Add("t")
            dtundamped.Columns.Add("u(t)")
            Dim time(mt) As Double
            Dim ut(mt) As Double
            Dim w As Double = (2 * Math.PI) / TP
            For i = 0 To t
                time(i) = i
                ut(i) = uo * Math.Cos(w * i) + (vo / w) * Math.Sin(w * i)

                dtundamped.Rows.Add()
                dtundamped.Rows(i)("Sn") = i + 1
                dtundamped.Rows(i)("t") = i
                dtundamped.Rows(i)("u(t)") = Math.Round(ut(i), 3)
            Next
            Dim lp As LinePlot = New LinePlot()
            lp.Label = "Undamped Free Response Curve"
            lp.OrdinateData = ut
            lp.AbscissaData = time
            Dim linepen As Pen = New Pen(Color.DarkBlue, 3)
            lp.Pen = linepen
            plot2d.Add(lp)

            If mFillCurve Then
                Dim bottom As LinePlot = New LinePlot
                Dim bottompen As Pen = New Pen(Color.Green, 3)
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

            plot2d.Title = "Undamped Free Vibration : T =" & TP & " , uo=" & uo & ", vo=" & vo
            plot2d.XAxis1.Label = "Time,t"
            plot2d.YAxis1.Label = "Displacement (u(t))"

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
            'make 0 to center
            'plot2d.XAxis1.WorldMin = plot2d.YAxis1.WorldMin
            'plot2d.XAxis1.WorldMax = plot2d.YAxis1.WorldMax

            plot2d.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            plot2d.Refresh()

            If dtundamped.Rows.Count > 0 Then
                If dgv IsNot Nothing Then
                    dgv.DataSource = dtundamped
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub
End Class
