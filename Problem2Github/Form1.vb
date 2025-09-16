Public Class EmptyFieldException
    Inherits ApplicationException

    Public Sub New(message As String)
        MyBase.New(message)
    End Sub
End Class
Public Class Form1

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        lblMessage.Text = ""

        Try

            If String.IsNullOrWhiteSpace(txtUsername.Text) Then
                Throw New EmptyFieldException("Username cannot be empty.")
            End If

            If String.IsNullOrWhiteSpace(txtPassword.Text) Then
                Throw New EmptyFieldException("Password cannot be empty.")
            End If


            If txtUsername.Text = "admin" AndAlso txtPassword.Text = "password123" Then
                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        Catch ex As EmptyFieldException
            lblMessage.ForeColor = Color.Red
            lblMessage.Text = ex.Message

        Catch ex As Exception

            lblMessage.ForeColor = Color.Red
            lblMessage.Text = "An unexpected error occurred: " & ex.Message
        End Try

    End Sub
End Class
