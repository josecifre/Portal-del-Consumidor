

Module EnviarEmail

    Public Const GL_EmailJoseCifre As String = "josecifre@tresbits.es"

    Public GL_EmailIncidencias As String
    Public GL_NombreAMostrar As String

    Public Class clEmailEnvios
        Public Shared Email As String
        Public Shared Puerto As Integer
        Public Shared Usuario As String
        Public Shared Pass As String
        Public Shared smtp As String
        Public Shared ResponderA As String
        Public Shared SSL As Boolean
    End Class


    Public Sub ConfigurarEmailEnvio()

        'If My.Settings.DondeApunto = "http://portalconsumidor.ainia.es" Then
        '    clEmailEnvios.Puerto = 587
        '    clEmailEnvios.Pass = "in1234#TB"
        '    clEmailEnvios.smtp = "mail.tresbits.es"
        '    clEmailEnvios.Email = "info@tresbits.es"
        '    clEmailEnvios.Usuario = "info@tresbits.es"
        '    clEmailEnvios.ResponderA = "info@tresbits.es"
        '    clEmailEnvios.SSL = False
        '    GL_EmailIncidencias = GL_EmailJoseCifre
        '    GL_NombreAMostrar = "ainia Consumer"
        'Else

        '    clEmailEnvios.Puerto = 25
        '    clEmailEnvios.Pass = ""
        '    clEmailEnvios.smtp = "172.26.1.15"

        '    clEmailEnvios.Email = "consumidores@ainia.es"
        '    clEmailEnvios.Usuario = "consumidores@ainia.es"
        '    clEmailEnvios.SSL = False
        '    clEmailEnvios.ResponderA = "consumidores@ainia.es"
        '    GL_EmailIncidencias = "consumidores@ainia.es"

        '    GL_NombreAMostrar = "ainia Consumer"
        'End If

        clEmailEnvios.SSL = True
        GL_EmailIncidencias = GL_EmailJoseCifre
        clEmailEnvios.Puerto = 587
        clEmailEnvios.Pass = "Ran97105"
        clEmailEnvios.smtp = "smtp.office365.com"
        clEmailEnvios.Email = "notificaciones@ainia.es"
        clEmailEnvios.Usuario = "notificaciones@ainia.es"
        clEmailEnvios.ResponderA = "consumidores@ainia.es"



        GL_NombreAMostrar = "ainia Consumer"


    End Sub
    Public Function EnviarCorreoConCuentaConfigurada(ByVal Origen As String, ByVal Destino As String, Optional ByVal Adjuntos As String = "", Optional ByVal Asunto As String = "", Optional ByVal Texto As String = "", Optional ByVal NombreAMostrar As String = "", Optional ByVal MostrarPantallaTexto As Boolean = False, Optional ByVal AnadirmeEnCopiaOculta As Boolean = False, Optional ByVal JCIFRE_En_CopiaOculta As Boolean = False) As Boolean


        Dim exito As Boolean = True

        Try

            Dim puerto As String
            Dim clave As String
            Dim usuario As String
            Dim smtpleido As String
            Dim SSL As Boolean
            'Dim Origen As String
            'Dim Destino As String = EmailDestino 'Recogemos el valor introducido
            Dim smtp As New System.Net.Mail.SmtpClient
            Dim msg As New System.Net.Mail.MailMessage

            ConfigurarEmailEnvio()


            puerto = clEmailEnvios.Puerto
            clave = clEmailEnvios.Pass
            smtpleido = clEmailEnvios.smtp
            usuario = clEmailEnvios.Usuario
            SSL = clEmailEnvios.SSL
            Origen = clEmailEnvios.Email

            msg.Subject = Asunto
            msg.Body = Texto

            msg.ReplyToList.Add(New System.Net.Mail.MailAddress(clEmailEnvios.ResponderA, NombreAMostrar))

            If NombreAMostrar = "" Then


                NombreAMostrar = GL_NombreAMostrar


            End If

            msg.From = New System.Net.Mail.MailAddress(Origen, NombreAMostrar)
            'Metemos todas las direcciones de destino
            Dim Reci() As String
            Reci = Split(Destino, ";")
            For i = 0 To Reci.Length - 1
                msg.To.Add(Reci(i))
                'mapi.AddRecipientTo(Reci(i))
            Next
            'msg.To.Add(Destino)
            If AnadirmeEnCopiaOculta Then
                msg.Bcc.Add(Origen)
            End If

            If JCIFRE_En_CopiaOculta Then
                msg.Bcc.Add(GL_EmailJoseCifre)
            End If

            msg.IsBodyHtml = False
            'Miramos si tiene algún fichero adjunto
            If Adjuntos <> "" Then
                'Metemos todos los adjuntos
                Dim adjtos() As String
                adjtos = Split(Adjuntos, ";")
                For i = 0 To adjtos.Length - 1
                    msg.Attachments.Add((New System.Net.Mail.Attachment(adjtos(i))))
                Next
            End If
            smtp.Host = smtpleido
            smtp.Port = puerto
            smtp.Credentials = New System.Net.NetworkCredential(usuario, clave)
            'si hace falta
            smtp.EnableSsl = SSL


            Try
                smtp.Send(msg)
            Catch ex As System.Net.WebException
                '  EscribeLog(ex.Message, EventLogEntryType.Error, 1)
                exito = False
            Catch ex As Exception
                'EscribeLog(ex.Message, EventLogEntryType.Error, 1)
                exito = False

            End Try
        Catch ex As Exception
            Return False
        End Try
        Return exito
    End Function

End Module
