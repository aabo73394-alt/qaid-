Public Class Form1
    Dim a(9), i As Integer

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' ضبط البداية والنهاية لشريط التقدم.
        ProgressBar1.Minimum = 0
        ProgressBar1.Maximum = UBound(a)
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        ' ادخال العناصر
        For i = 0 To 9
            a(i) = InputBox("Enter number")
            ListBox1.Items.Add(a(i))
            ' ضبط التقدم الشريط التقدم عند ادخال عناصر المصفوفة
            ProgressBar1.Value = i
            Label4.Text = i
        Next
        ' 
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        ' فرز العناصر تصاعديا
        Array.Sort(a)
        For i = 0 To 9
            ListBox2.Items.Add(a(i))
        Next
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        ' قزل العناصر تنازلياً
        Array.Reverse(a)
        For i = 0 To 9
            ListBox3.Items.Add(a(i))
        Next
    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        ' الحد الأعلى للمصفوفة
        ListBox4.Items.Add(UBound(a))
    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        ' اكبر عنصر
        Dim max As Integer
        max = a(0)
        For i = 1 To 9
            If max < a(i) Then
                max = a(i)
            End If
        Next
        ListBox5.Items.Add(max)
    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        ' الحد الأدنى للمصفوفة
        ListBox6.Items.Add(LBound(a))
    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        ' اصغر عنصر
        Dim min As Integer
        min = a(0)
        For i = 1 To 9
            If min > a(i) Then
                min = a(i)
            End If
        Next
        ListBox7.Items.Add(min)
    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        ' مجموع العناصر
        Dim sum As Integer
        sum = 0
        For i = 0 To 9
            sum = sum + a(i)
        Next
        ListBox8.Items.Add(sum)
    End Sub

    Private Sub Button9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button9.Click
        ' الوسط الحسابي للعناصر
        Dim sum As Integer
        Dim average As Single
        sum = 0
        For i = 0 To 9
            sum = sum + a(i)
        Next
        average = sum / 10
        ListBox9.Items.Add(average)
    End Sub
End Class