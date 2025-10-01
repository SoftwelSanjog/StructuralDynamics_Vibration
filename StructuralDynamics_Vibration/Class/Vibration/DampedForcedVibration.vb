Imports NPlot
Imports NPlot.Windows
Imports StructuralDynamics_Vibration
Imports System.ComponentModel
Public Class DampedForcedVibration
    Implements IGraphDrawable
    Private minfoText As String
    Private mInitialDisplacement As Double
    Private mInitialVelocity As Double
    Private mShowGrid As Boolean
    Private mFillCurve As Boolean
    Private mtime As Double
    Private mOmega As Double
    Private mOmegaN As Double
    Private mPo As Double
    Private mK As Double
    Private mtimestep As Single
    Private mzeta As Double
    Public Sub New()

    End Sub
    Public Sub New(uo As Double, vo As Double, w As Double, wn As Double, p0 As Double, k As Double, zeta As Double, time As Double, tstep As Double)
        mInitialDisplacement = uo
        mInitialVelocity = vo
        mtime = time
        mOmega = w
        mOmegaN = wn
        mPo = p0
        mK = k
        mtimestep = tstep
        mzeta = zeta
    End Sub
    <Description("Force"), Category("Damped Forced Vibration")>
    Public Property Po As Double
        Get
            Return mPo
        End Get
        Set(value As Double)
            mPo = value
        End Set
    End Property
    <Description("K"), Category("Damped Forced Vibration")>
    Public Property K As Double
        Get
            Return mK
        End Get
        Set(value As Double)
            mK = value
        End Set
    End Property
    <Description("Zeta"), DisplayName("ζ"), Category("Damped Forced Vibration")>
    Public Property zeta As Double
        Get
            Return mzeta
        End Get
        Set(value As Double)
            mzeta = value
        End Set
    End Property
    <Description("w"), Category("Damped Forced Vibration")>
    Public Property Omega As Double
        Get
            Return mOmega
        End Get
        Set(value As Double)
            mOmega = value
        End Set
    End Property
    <Description("wn"), Category("Damped Forced Vibration")>
    Public Property OmegaN As Double
        Get
            Return mOmegaN
        End Get
        Set(value As Double)
            mOmegaN = value
        End Set
    End Property
    <Description("wD"), Category("Damped Forced Vibration"), [ReadOnly](True)>
    Public ReadOnly Property OmegaD As Double
        Get
            Return mOmegaN * Math.Sqrt(1 - zeta ^ 2)
        End Get
    End Property
    <Description("Show Grid"), Category("Damped Forced Vibration")>
    Public Property showGrid As Boolean
        Get
            Return mShowGrid
        End Get
        Set(value As Boolean)
            mShowGrid = value
        End Set
    End Property
    <Description("Fill Curve"), Category("Damped Forced Vibration"), [ReadOnly](True)>
    Public Property FillCurve As Boolean
        Get
            Return mFillCurve
        End Get
        Set(value As Boolean)
            mFillCurve = value
        End Set
    End Property
    <Description("Info Text"), Category("Damped Forced Vibration"), [ReadOnly](True)>
    Public ReadOnly Property infoText As String
        Get
            minfoText = ""
            minfoText += "Damped Forced Vibration"
            minfoText += "By: Sanjog Shakya"
            Return minfoText
        End Get
    End Property
    <Description("U0"), Category("Damped Forced Vibration")>
    Public Property uo As Double
        Get
            Return mInitialDisplacement
        End Get
        Set(value As Double)
            mInitialDisplacement = value
        End Set
    End Property
    <Description("V0"), Category("Damped Forced Vibration")>
    Public Property vo As Double
        Get
            Return mInitialVelocity
        End Get
        Set(value As Double)
            mInitialVelocity = value
        End Set
    End Property
    <Description("Enter Nos. of ordinate point for time ordinate."), DisplayName("T"), Category("Damped Forced Vibration")>
    Public Property time As Double
        Get
            Return mtime
        End Get
        Set(value As Double)

            mtime = value
        End Set
    End Property
    <Description("Time Step"), Category("Damped Forced Vibration")>
    Public Property timeStep As Single
        Get
            Return mtimestep
        End Get
        Set(value As Single)
            mtimestep = value
        End Set
    End Property
    Public Sub DrawGraph(plot2d As NPlot.Windows.PlotSurface2D, Optional ByVal dgv As DataGridView = Nothing) Implements IGraphDrawable.DrawGraph
        plot2d.Clear()
        Dim time(0) As Double
        Dim ut_Transient(0) As Double
        Dim ut_Steady(0) As Double
        Dim ut_Total(0) As Double
        Try
            Dim dtundamped As New DataTable("Damped")
            dtundamped.Columns.Add("Sn")
            dtundamped.Columns.Add("t")
            dtundamped.Columns.Add("u(t)_Transient")
            dtundamped.Columns.Add("u(t)_Steady")
            dtundamped.Columns.Add("u(t)_total")
            Dim arrsize As Integer = Int((mtime / mtimestep))
            Dim A, B, C, D As Double
            Dim ratiop0k As Double = mPo / mK
            Dim Beta As Double = mOmega / mOmegaN
            Dim zetabeta As Double = 2 * zeta * Beta
            Dim denomWbyWn As Double = 1 - (Beta) ^ 2
            Dim j As Integer = 0
            D = -ratiop0k * (zetabeta / ((denomWbyWn) ^ 2 + (zetabeta) ^ 2))
            A = mInitialDisplacement - D
            C = ratiop0k * (denomWbyWn / ((denomWbyWn) ^ 2 + (zetabeta) ^ 2))
            B = (vo + (uo - D) * zeta * OmegaN - C * Omega) / OmegaD

            For t As Single = 0 To mtime Step mtimestep
                ReDim Preserve ut_Transient(j)
                ReDim Preserve ut_Steady(j)
                ReDim Preserve ut_Total(j)
                ReDim Preserve time(j)
                ut_Transient(j) = Math.Exp(-zeta * OmegaN * t) * (A * Math.Cos(OmegaD * t) + B * Math.Sin(OmegaD * t))
                ut_Steady(j) = C * Math.Sin(Omega * t) + D * Math.Cos(Omega * t)
                ut_Total(j) = ut_Transient(j) + ut_Steady(j)

                dtundamped.Rows.Add()
                dtundamped.Rows(j)("Sn") = j + 1
                dtundamped.Rows(j)("t") = Math.Round(t, 3)
                dtundamped.Rows(j)("u(t)_Transient") = Math.Round(ut_Transient(j), 3)
                dtundamped.Rows(j)("u(t)_Steady") = Math.Round(ut_Steady(j), 3)
                dtundamped.Rows(j)("u(t)_total") = Math.Round(ut_Total(j), 3)
                time(j) = t
                j += 1
            Next
            Dim lpTrasient As LinePlot = New LinePlot()
            lpTrasient.OrdinateData = ut_Transient
            lpTrasient.AbscissaData = time
            Dim Trasientpen As Pen = New Pen(Color.Blue, 3)
            lpTrasient.Pen = Trasientpen
            plot2d.Add(lpTrasient)
            lpTrasient.Label = "Trasient State"

            Dim lpSteady As LinePlot = New LinePlot()
            lpSteady.OrdinateData = ut_Steady
            lpSteady.AbscissaData = time
            Dim Steadypen As Pen = New Pen(Color.Red, 3)
            lpSteady.Pen = Steadypen
            plot2d.Add(lpSteady)
            lpSteady.Label = "Steady State"

            Dim lpTotal As LinePlot = New LinePlot()
            lpTotal.OrdinateData = ut_Total
            lpTotal.AbscissaData = time
            Dim Totalpen As Pen = New Pen(Color.ForestGreen, 3)
            lpTotal.Pen = Totalpen
            plot2d.Add(lpTotal)
            lpTotal.Label = "Total"
            'If mFillCurve Then
            '    Dim bottom As LinePlot = New LinePlot
            '    Dim bottompen As Pen = New Pen(Color.Green, 3)
            '    bottom.Pen = bottompen
            '    'Equation of straight line
            '    Dim x(mtime) As Double
            '    Dim y(mtime) As Double
            '    For i = 0 To mtime
            '        x(i) = i
            '        y(i) = 0.0F
            '    Next
            '    bottom.OrdinateData = y
            '    bottom.AbscissaData = x

            '    Dim fr As FilledRegion = New FilledRegion(lpTrasient, bottom)
            '    fr.RectangleBrush = New RectangleBrushes.Vertical(Color.FromArgb(255, 255, 240), Color.FromArgb(240, 250, 255))
            '    plot2d.Add(fr)
            'End If
            If mShowGrid Then
                plot2d.Add(New Grid())
            End If

            plot2d.Title = "Damped Forced Vibration"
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
