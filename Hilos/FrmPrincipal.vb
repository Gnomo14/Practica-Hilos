Imports System.Threading
Public Class FrmPrincipal
    Public Sub LongProcess()
        Dim Index As Integer
        For Index = 0 To 1000
            Application.DoEvents()
        Next
        MsgBox("Hilo terminado")
    End Sub

    Private Sub FrmPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnHilos_Click(sender As Object, e As EventArgs) Handles btnHilos.Click
        Dim t As Thread
        t = New Thread(AddressOf LongProcess)
        t.Start()
        MsgBox("Programa terminado")
    End Sub

    Private Sub btnSinHilos_Click(sender As Object, e As EventArgs) Handles btnSinHilos.Click
        Call LongProcess()
        MsgBox("Programa terminado")
    End Sub
End Class
