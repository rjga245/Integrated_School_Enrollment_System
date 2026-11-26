Imports System.Drawing.Drawing2D

Public Module OverviewChartRenderer
    Public Sub RenderBarChart(target As PictureBox, points As List(Of KeyValuePair(Of String, Decimal)), title As String)
        If target Is Nothing Then
            Return
        End If

        Dim width = Math.Max(280, target.ClientSize.Width)
        Dim height = Math.Max(160, target.ClientSize.Height)
        Dim oldImage = target.Image
        Dim bmp As New Bitmap(width, height)

        Using g = Graphics.FromImage(bmp)
            g.Clear(Color.White)
            g.SmoothingMode = SmoothingMode.AntiAlias

            Using titleFont As New Font("Cambria", 10.0F, FontStyle.Bold)
                g.DrawString(title, titleFont, Brushes.Black, 8, 6)
            End Using

            If points Is Nothing OrElse points.Count = 0 Then
                Using msgFont As New Font("Cambria", 9.0F)
                    g.DrawString("No data available.", msgFont, Brushes.DimGray, 8, 28)
                End Using
            Else
                Dim marginLeft = 42
                Dim marginTop = 28
                Dim marginRight = 10
                Dim marginBottom = 38
                Dim chartWidth = Math.Max(80, width - marginLeft - marginRight)
                Dim chartHeight = Math.Max(60, height - marginTop - marginBottom)

                g.DrawLine(Pens.Gray, marginLeft, marginTop, marginLeft, marginTop + chartHeight)
                g.DrawLine(Pens.Gray, marginLeft, marginTop + chartHeight, marginLeft + chartWidth, marginTop + chartHeight)

                Dim maxValue = Math.Max(1D, points.Max(Function(p) p.Value))
                Dim slotWidth = chartWidth / CDbl(points.Count)
                Dim barWidth = Math.Max(16, CInt(slotWidth * 0.55D))

                Using valueFont As New Font("Cambria", 8.0F, FontStyle.Bold),
                      labelFont As New Font("Cambria", 8.0F),
                      barBrush As New SolidBrush(Color.FromArgb(130, 28, 43))

                    For i = 0 To points.Count - 1
                        Dim v = points(i).Value
                        Dim barHeight = CInt((v / maxValue) * chartHeight)
                        Dim x = CInt(marginLeft + (i * slotWidth) + ((slotWidth - barWidth) / 2D))
                        Dim y = marginTop + chartHeight - barHeight
                        Dim rect As New Rectangle(x, y, barWidth, Math.Max(1, barHeight))
                        g.FillRectangle(barBrush, rect)
                        g.DrawRectangle(Pens.WhiteSmoke, rect)

                        Dim valueText = v.ToString("N0")
                        Dim valueSize = g.MeasureString(valueText, valueFont)
                        g.DrawString(valueText, valueFont, Brushes.Black, x + (barWidth - valueSize.Width) / 2, Math.Max(2, y - valueSize.Height - 2))

                        Dim labelRect As New RectangleF(CSng(marginLeft + (i * slotWidth)), marginTop + chartHeight + 4, CSng(slotWidth), 26)
                        Dim fmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Near}
                        g.DrawString(ShortLabel(points(i).Key), labelFont, Brushes.DimGray, labelRect, fmt)
                    Next
                End Using
            End If
        End Using

        target.Image = bmp
        If oldImage IsNot Nothing Then oldImage.Dispose()
    End Sub

    Public Sub RenderLineChart(target As PictureBox, points As List(Of KeyValuePair(Of String, Decimal)), title As String)
        If target Is Nothing Then
            Return
        End If

        Dim width = Math.Max(280, target.ClientSize.Width)
        Dim height = Math.Max(160, target.ClientSize.Height)
        Dim oldImage = target.Image
        Dim bmp As New Bitmap(width, height)

        Using g = Graphics.FromImage(bmp)
            g.Clear(Color.White)
            g.SmoothingMode = SmoothingMode.AntiAlias

            Using titleFont As New Font("Cambria", 10.0F, FontStyle.Bold)
                g.DrawString(title, titleFont, Brushes.Black, 8, 6)
            End Using

            If points Is Nothing OrElse points.Count = 0 Then
                Using msgFont As New Font("Cambria", 9.0F)
                    g.DrawString("No data available.", msgFont, Brushes.DimGray, 8, 28)
                End Using
            Else
                Dim marginLeft = 42
                Dim marginTop = 28
                Dim marginRight = 10
                Dim marginBottom = 38
                Dim chartWidth = Math.Max(80, width - marginLeft - marginRight)
                Dim chartHeight = Math.Max(60, height - marginTop - marginBottom)

                g.DrawLine(Pens.Gray, marginLeft, marginTop, marginLeft, marginTop + chartHeight)
                g.DrawLine(Pens.Gray, marginLeft, marginTop + chartHeight, marginLeft + chartWidth, marginTop + chartHeight)

                Dim maxValue = Math.Max(1D, points.Max(Function(p) p.Value))
                Dim stepX = If(points.Count > 1, chartWidth / CDbl(points.Count - 1), 0D)
                Dim linePoints As New List(Of PointF)

                For i = 0 To points.Count - 1
                    Dim x = CSng(marginLeft + (i * stepX))
                    Dim y = CSng(marginTop + chartHeight - ((points(i).Value / maxValue) * chartHeight))
                    linePoints.Add(New PointF(x, y))
                Next

                Using linePen As New Pen(Color.FromArgb(201, 98, 32), 2.5F),
                      pointBrush As New SolidBrush(Color.FromArgb(130, 28, 43)),
                      valueFont As New Font("Cambria", 8.0F, FontStyle.Bold),
                      labelFont As New Font("Cambria", 8.0F)

                    If linePoints.Count > 1 Then
                        g.DrawLines(linePen, linePoints.ToArray())
                    End If

                    For i = 0 To linePoints.Count - 1
                        Dim p = linePoints(i)
                        g.FillEllipse(pointBrush, p.X - 4, p.Y - 4, 8, 8)

                        Dim valueText = points(i).Value.ToString("N0")
                        Dim valueSize = g.MeasureString(valueText, valueFont)
                        g.DrawString(valueText, valueFont, Brushes.Black, p.X - (valueSize.Width / 2), Math.Max(2, p.Y - valueSize.Height - 4))

                        Dim xLabel = CSng(marginLeft + (i * If(points.Count > 1, chartWidth / CDbl(points.Count), chartWidth)))
                        Dim labelRect As New RectangleF(xLabel, marginTop + chartHeight + 4, CSng(If(points.Count > 0, chartWidth / CDbl(points.Count), chartWidth)), 26)
                        Dim fmt As New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Near}
                        g.DrawString(ShortLabel(points(i).Key), labelFont, Brushes.DimGray, labelRect, fmt)
                    Next
                End Using
            End If
        End Using

        target.Image = bmp
        If oldImage IsNot Nothing Then oldImage.Dispose()
    End Sub

    Private Function ShortLabel(value As String) As String
        If String.IsNullOrWhiteSpace(value) Then
            Return "N/A"
        End If
        Dim clean = value.Trim()
        Return If(clean.Length <= 12, clean, clean.Substring(0, 12) & "...")
    End Function
End Module
