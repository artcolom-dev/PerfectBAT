Imports System.IO
Imports MaterialSkin

Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SkinManager.Theme = MaterialSkinManager.Themes.DARK
        SkinManager.ColorScheme = New ColorScheme(Primary.Back2, Primary.Back2, Primary.Back2, Accent.Green, TextShade.WHITE)
    End Sub

    Dim SkinManager As MaterialSkinManager = MaterialSkinManager.Instance

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub MaterialTabSelector1_Click(sender As Object, e As EventArgs) Handles MaterialTabSelector1.Click

    End Sub

    Private Sub BunifuCustomTextbox1_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub BunifuImageButton1_Click(sender As Object, e As EventArgs) Handles BunifuImageButton1.Click
        Application.Exit()
    End Sub

    Private Sub BunifuMetroTextbox1_OnValueChanged(sender As Object, e As EventArgs) Handles BunifuMetroTextbox1.OnValueChanged

    End Sub

    Private Sub BunifuMetroTextbox3_OnValueChanged(sender As Object, e As EventArgs) Handles BunifuMetroTextbox3.OnValueChanged

    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click

    End Sub

    Private Sub BunifuDropdown1_onItemSelected(sender As Object, e As EventArgs) Handles BunifuDropdown1.onItemSelected

    End Sub

    Private Sub MaterialFlatButton1_Click(sender As Object, e As EventArgs) Handles MaterialFlatButton1.Click
        Dim color As String
        If BunifuDropdown1.selectedValue = "Red" Then
            color = "C"
        End If
        Dim str As String = String.Empty
        str += "@echo off"
        str += vbNewLine
        str += "title " & BunifuMetroTextbox1.Text & " " & BunifuMetroTextbox2.Text & ""
        str += vbNewLine
        str += "color " & color & ""
        str += vbNewLine
        str += "goto start"
        str += vbNewLine
        str += ":start"
        str += vbNewLine
        str += "set /p Menu=" & BunifuMetroTextbox3.Text & ""
        str += vbNewLine
        If BunifuMetroTextbox4.Text = "2" Then
            str += "if /i '%Menu%'=='1' goto 1"
            str += vbNewLine
            str += "if /i '%Menu%'=='2' goto 2"
            str += vbNewLine
        End If
        If BunifuMetroTextbox4.Text = "1" Then
            str += "if /i '%Menu%'=='1' goto 1"
            str += vbNewLine
            str += ":1"
            str += vbNewLine
        End If
        str += "cls"
        If MaterialCheckBox1.Checked = True Then
            str += vbNewLine
            str += "netsh int tcp set global rss=enabled"
            str += vbNewLine
            str += "netsh int tcp set global chimney=disabled"
            str += vbNewLine
            str += "netsh int tcp set supplemental Internet congestionprovider=CTCP"
            str += vbNewLine
            str += "netsh int tcp set global ecncapability=disabled"
            str += vbNewLine
            str += "netsh int tcp set global timestamps=disabled"
            str += vbNewLine
            str += "netsh int tcp set global initialRto=2000"
            str += vbNewLine
            str += "netsh int tcp set global rsc=disabled"
            str += vbNewLine
            str += "netsh int tcp set global nonsackrttresiliency=disabled"
            str += vbNewLine
            str += "netsh int tcp set global maxsynretransmissions=2"
            str += vbNewLine
            str += "netsh int tcp set global fastopen=enabled"
            str += vbNewLine
            str += "netsh int tcp set global fastopenfallback=enabled"
            str += vbNewLine
            str += "netsh int tcp set global pacingprofile=off"
            str += vbNewLine
            str += "cls"
            str += vbNewLine
            str += "pause"
            str += vbNewLine
            str += "cls"
            str += vbNewLine
            str += "goto exit"
            str += vbNewLine
        End If
        If BunifuMetroTextbox4.Text = "2" Then
            str += ":2"
            str += vbNewLine
            str += "cls"
        End If
        If BunifuMetroTextbox4.Text = "1" Then
        End If
        If MaterialCheckBox2.Checked = True Then
            str += vbNewLine
            str += "del /s /f /q c:\windows\temp\*.*"
            str += vbNewLine
            str += "rd /s /q c:\windows\temp"
            str += vbNewLine
            str += "md c:\windows\temp"
            str += vbNewLine
            str += "del /s /f /q C:\WINDOWS\Prefetch"
            str += vbNewLine
            str += "del /s /f /q %temp%\*.*"
            str += vbNewLine
            str += "rd /s /q %temp%"
            str += vbNewLine
            str += "md %temp%"
            str += vbNewLine
            str += "deltree /y c:\windows\tempor~1"
            str += vbNewLine
            str += "deltree /y c:\windows\temp"
            str += vbNewLine
            str += "deltree /y c:\windows\tmp"
            str += vbNewLine
            str += "deltree /y c:\windows\ff*.tmp"
            str += vbNewLine
            str += "deltree /y c:\windows\history"
            str += vbNewLine
            str += "deltree /y c:\windows\cookies"
            str += vbNewLine
            str += "deltree /y c:\windows\recent"
            str += vbNewLine
            str += "cls"
            str += vbNewLine
            str += "pause"
            str += vbNewLine
            str += "cls"
            str += vbNewLine
            str += "goto exit"
            str += vbNewLine
        End If
        str += "cls"
        str += vbNewLine
        str += ":exit"
        str += vbNewLine
        str += "set /p Exit=" & BunifuMetroTextbox5.Text & ""
        str += vbNewLine
        str += "if /i '%Exit%'=='Yes' goto final"
        str += vbNewLine
        str += "if /i '%Exit%'=='No' goto start"
        str += vbNewLine
        str += ":final"
        str += vbNewLine
        str += "exit"

        RichTextBox1.Text = str
    End Sub

    Private Sub MaterialFlatButton2_Click(sender As Object, e As EventArgs) Handles MaterialFlatButton2.Click
        If SaveFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            Dim sw As New StreamWriter(SaveFileDialog1.FileName)
            sw.Write(RichTextBox1.Text)
            sw.Close()
        End If
    End Sub

    Private Sub BunifuMetroTextbox4_OnValueChanged(sender As Object, e As EventArgs) Handles BunifuMetroTextbox4.OnValueChanged

    End Sub

    Private Sub MaterialCheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles MaterialCheckBox1.CheckedChanged

    End Sub

    Private Sub RichTextBox1_TextChanged(sender As Object, e As EventArgs) Handles RichTextBox1.TextChanged

    End Sub

    Private Sub TabPage1_Click(sender As Object, e As EventArgs) Handles TabPage1.Click

    End Sub

    Private Sub MaterialCheckBox2_CheckedChanged(sender As Object, e As EventArgs) Handles MaterialCheckBox2.CheckedChanged

    End Sub
End Class
