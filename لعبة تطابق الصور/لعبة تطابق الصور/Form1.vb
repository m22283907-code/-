
Public Class Form1



    Dim firstButton As Button = Nothing
        Dim secondButton As Button = Nothing
        Dim timeLeft As Integer = 10

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        PictureBox1.Image = My.Resources._1

        PictureBox6.Image = My.Resources._1

        PictureBox2.Image = My.Resources._4
        PictureBox4.Image = My.Resources._4

        PictureBox3.Image = My.Resources._5

        PictureBox5.Image = My.Resources._5


        Label1.Text = "الوقت: " & timeLeft
        Timer2.Start()
        End Sub


    Private Sub Buttons_Click(sender As Object, e As EventArgs) _
    Handles Button1.Click, Button2.Click, Button3.Click,
            Button4.Click, Button5.Click, Button6.Click


            Dim clickedButton As Button = CType(sender, Button)


        clickedButton.Visible = False

            If firstButton Is Nothing Then
                firstButton = clickedButton
            Else
                secondButton = clickedButton


            Dim pic1 As PictureBox = CType(Me.Controls("PictureBox" & firstButton.Name.Replace("Button", "")), PictureBox)
                Dim pic2 As PictureBox = CType(Me.Controls("PictureBox" & secondButton.Name.Replace("Button", "")), PictureBox)



            If pic1.Tag.ToString() = pic2.Tag.ToString() Then
                firstButton = Nothing
                secondButton = Nothing
            Else

                Timer1.Start()
                End If
            End If


        If Button1.Visible = False And Button2.Visible = False And Button3.Visible = False And
           Button4.Visible = False And Button5.Visible = False And Button6.Visible = False Then
                Timer2.Stop()
            MessageBox.Show("مبروك لقد فزت", "الفوز")

        End If

        End Sub



    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Timer1.Stop()

        firstButton.Visible = True
        secondButton.Visible = True

        firstButton = Nothing
        secondButton = Nothing
    End Sub
    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        timeLeft -= 1
        Label1.Text = "الوقت: " & timeLeft

        If timeLeft = 0 Then
            Timer2.Stop()
            MessageBox.Show("انتهى الوقت حاول مرة أخرى", "انتهى الوقت")

            Button1.Visible = True
            Button2.Visible = True
            Button3.Visible = True
            Button4.Visible = True
            Button5.Visible = True
            Button6.Visible = True

            firstButton = Nothing
            secondButton = Nothing
            timeLeft = 10
            Label1.Text = "الوقت: " & timeLeft

            Timer2.Start()
        End If
    End Sub

End Class


