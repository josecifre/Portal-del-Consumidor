Imports System.Net
Imports System.Net.Mail
Imports System.ServiceModel.Channels
Imports System.ServiceModel.Dispatcher

Public Class RestAuthorizationManager
    Inherits ServiceAuthorizationManager


    ' <summary>

    ' Method source sample taken from here: http://bit.ly/1hUa1LR  

    ' </summary>

    Protected Overrides Function CheckAccessCore(operationContext As OperationContext) As Boolean
        'Return True

        'El usuario es el código del cliente
        'La pass seré Med + código de cliente encriptado.


        'Extract the Authorization header, and parse out the credentials converting the Base64 string:
        'Configurar()
        'EscribirEnControl("llego1")

        'Dim config As New System.Web.Http.HttpConfiguration
        'Dim Cors = New System.Web.Http.Cors.EnableCorsAttribute("*", "*", "*")
        'config.EnableCors(Cors)
        Dim IncominAntes As String = operationContext.IncomingMessageHeaders.To.AbsolutePath
        Dim IncominMesHead As String = operationContext.IncomingMessageHeaders.To.AbsolutePath

        'EscribirEnControl("IncominMesHead: " & IncominMesHead)

        IncominMesHead = Replace(IncominMesHead, "wsAConsumerPruebas", "",,, CompareMethod.Text)
        IncominMesHead = Replace(IncominMesHead, "wsAConsumer.svc", "",,, CompareMethod.Text)
        IncominMesHead = Replace(IncominMesHead, "wsAConsumer", "",,, CompareMethod.Text)
        IncominMesHead = Replace(IncominMesHead, "https://consumolabmanagement.consumolab.es/", "",,, CompareMethod.Text)
        IncominMesHead = Replace(IncominMesHead, "/", "",,, CompareMethod.Text)


        Dim Token As String

        If IsNothing(WebOperationContext.Current.IncomingRequest.Headers("Authorization")) Then
            Token = ""
        Else
            Token = WebOperationContext.Current.IncomingRequest.Headers("Authorization")
        End If

        Dim TodoOK As Boolean = True

        Dim IdUsu As Integer
        Dim p As String = ""

        '   EscribirEnControl("IncominMesHead: " & IncominMesHead)

        If EsFuncionDeAutenticacion(IncominMesHead) Then
            Return True
        End If

        If (Token IsNot Nothing) AndAlso (Token <> String.Empty) Then


            Dim svcCredentials As String()

            Try
                svcCredentials = System.Text.ASCIIEncoding.ASCII.GetString(Convert.FromBase64String(Token.Substring(6))).Split(":"c)
                Token = Token.Substring(6)
            Catch ex As Exception
                TodoOK = False
            End Try


            If TodoOK Then
                Dim user = New With {
                                       Key .Name = svcCredentials(0),
                                       Key .Password = svcCredentials(1)
                                      }

                IdUsu = user.Name
                p = user.Password

                If EsFuncionDeAinia(IncominMesHead) AndAlso p <> "-4" Then
                    Dim clResul As New clResultado
                    clResul.Codigo = -1
                    clResul.Mensaje = "Error en la autorización 3"
                    Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
                    Throw fe
                    Return False
                End If

                Dim Sel As String
                Configurar()
                Dim bd As New BaseDatos

                Select Case p
                    Case "-1"
                        Sel = "SELECT COUNT(*) FROM ConsumidoresPteRegistro WHERE Id = " & IdUsu & " AND TokenTemporal = '" & Token & "'"
                        ' EscribirEnControl("SEL Token: " & Sel)
                        Dim Cuantos As Integer
                        Cuantos = bd.Execute(Sel, False, 0)
                        If Cuantos = 0 Then
                            Dim clResul As New clResultado
                            clResul.Codigo = -1111
                            clResul.Mensaje = "Error en la autorización. Token Caducado. Vuelva a inciar Sesion"
                            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
                            Throw fe

                        End If

                        bd.CerrarBD()
                        '     EscribirEnControl("Token3:" & Token)
                        Return True

                    Case "-2"
                        Sel = "SELECT COUNT(*) FROM CambiosContrasenaPte WHERE ContadorConsumidor = " & IdUsu & " AND TokenTemporal = '" & Token & "'" ' And PendienteCompletarRegistro = 1"
                        ' EscribirEnControl("SEL Token: " & Sel)
                        Dim Cuantos As Integer
                        Cuantos = bd.Execute(Sel, False, 0)
                        If Cuantos = 0 Then
                            Dim clResul As New clResultado
                            clResul.Codigo = -1111
                            clResul.Mensaje = "Error en la autorización. Token Caducado. Vuelva a inciar Sesion"
                            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
                            Throw fe

                        End If

                        bd.CerrarBD()
                        '     EscribirEnControl("Token3:" & Token)
                        Return True

                    Case "-3"
                        Sel = "SELECT COUNT(*) FROM ConsumidoresPteRegistro WHERE Id = " & IdUsu & " AND TokenTemporal = '" & Token & "'"
                        ' EscribirEnControl("SEL Token: " & Sel)
                        Dim Cuantos As Integer
                        Cuantos = bd.Execute(Sel, False, 0)
                        If Cuantos = 0 Then
                            Dim clResul As New clResultado
                            clResul.Codigo = -1111
                            clResul.Mensaje = "Error en la autorización. Token Caducado. Vuelva a inciar Sesion"
                            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
                            Throw fe

                        End If

                        bd.CerrarBD()
                        '     EscribirEnControl("Token3:" & Token)



                        Return True

                    Case -4
                        Sel = "SELECT COUNT(*) FROM UsuTokenAinia WHERE IdUsu = " & IdUsu & " AND Token = '" & Token & "' AND FinToken >= '" & Microsoft.VisualBasic.Format(Now, "yyyyMMdd HH:mm:ss") & "'"
                        ' EscribirEnControl("SEL Token: " & Sel)
                        Dim Cuantos As Integer
                        Cuantos = bd.Execute(Sel, False, 0)

                        If Cuantos = 0 Then
                            Dim clResul As New clResultado
                            clResul.Codigo = -1111
                            clResul.Mensaje = "Error en la autorización. Token Caducado. Vuelva a inciar Sesion"
                            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
                            Throw fe
                        Else
                            '  InsertarUltimoAcceso(IdUsu)
                            'Sel = "UPDATE UsuToken SET FinToken = '" & Microsoft.VisualBasic.Format(DateAdd(DateInterval.Minute, 120, Now), "yyyyMMdd HH:mm:ss") & "' WHERE IdUsu = " & IdUsu & " AND Token = '" & Token & "' AND FinToken >= '" & Microsoft.VisualBasic.Format(Now, "yyyyMMdd HH:mm:ss") & "'"
                            'bd.Execute(Sel,,, False)
                        End If

                        bd.CerrarBD()
                        '     EscribirEnControl("Token3:" & Token)
                        Return True

                    Case -9
                        Sel = "SELECT COUNT(*) FROM PrevioBaja WHERE Id = " & IdUsu & " AND TokenTemporal = '" & Token & "'"
                        ' EscribirEnControl("SEL Token: " & Sel)
                        Dim Cuantos As Integer
                        Cuantos = bd.Execute(Sel, False, 0)

                        If Cuantos = 0 Then
                            Dim clResul As New clResultado
                            clResul.Codigo = -1111
                            clResul.Mensaje = "Error en la autorización. Token Caducado. Vuelva a inciar Sesion"
                            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
                            Throw fe
                        Else
                            '  InsertarUltimoAcceso(IdUsu)
                            'Sel = "UPDATE UsuToken SET FinToken = '" & Microsoft.VisualBasic.Format(DateAdd(DateInterval.Minute, 120, Now), "yyyyMMdd HH:mm:ss") & "' WHERE IdUsu = " & IdUsu & " AND Token = '" & Token & "' AND FinToken >= '" & Microsoft.VisualBasic.Format(Now, "yyyyMMdd HH:mm:ss") & "'"
                            'bd.Execute(Sel,,, False)
                        End If

                        bd.CerrarBD()
                        '     EscribirEnControl("Token3:" & Token)
                        Return True
                    Case Else
                        Sel = "SELECT COUNT(*) FROM UsuToken WHERE IdUsu = " & IdUsu & " AND Token = '" & Token & "' AND FinToken >= '" & Microsoft.VisualBasic.Format(Now, "yyyyMMdd HH:mm:ss") & "'"
                        ' EscribirEnControl("SEL Token: " & Sel)
                        Dim Cuantos As Integer
                        Cuantos = bd.Execute(Sel, False, 0)

                        If Cuantos = 0 Then
                            Dim clResul As New clResultado
                            clResul.Codigo = -1111
                            clResul.Mensaje = "Error en la autorización. Token Caducado. Vuelva a inciar Sesion"
                            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
                            Throw fe
                        Else
                            '  InsertarUltimoAcceso(IdUsu)
                            'Sel = "UPDATE UsuToken SET FinToken = '" & Microsoft.VisualBasic.Format(DateAdd(DateInterval.Minute, 120, Now), "yyyyMMdd HH:mm:ss") & "' WHERE IdUsu = " & IdUsu & " AND Token = '" & Token & "' AND FinToken >= '" & Microsoft.VisualBasic.Format(Now, "yyyyMMdd HH:mm:ss") & "'"
                            'bd.Execute(Sel,,, False)
                        End If

                        bd.CerrarBD()
                        '     EscribirEnControl("Token3:" & Token)
                        Return True

                End Select



            Else

                Dim clResul As New clResultado
                clResul.Codigo = -1
                clResul.Mensaje = "Error en la autorización 1"
                Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
                Throw fe
                Return False
                'User is authrized and originating call will proceed

            End If
        Else
            Dim clResul As New clResultado
            clResul.Codigo = -1
            clResul.Mensaje = "Error en la autorización 2"
            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe
            Return False
            'User is authrized and originating call will proceed

        End If

        '    If TodoOK Then
        '        Configurar()

        '    Else



        '    Dim clResul As New clResultado
        '        clResul.Codigo = -1
        '        clResul.Mensaje = "Usuario no autorizado." ' Usu: " & usu & " Pass: " & p & " Header: " & authHeader
        '        Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
        '        Throw fe

        '        'WebOperationContext.Current.OutgoingResponse.Headers.Add("WWW-Authenticate: Basic realm=""wsAConsumer""")
        '        'Throw New WebFaultException(HttpStatusCode.Unauthorized)
        '        ''Throw an exception with the associated HTTP status code equivalent to HTTP status 401



        '    End If
        '    Return TodoOK

        'Else

        '    Dim Voy As String = ""

        '    Try
        '        '   Configurar()
        '        'If (authHeader IsNot Nothing) AndAlso (authHeader <> String.Empty) Then
        '        '    '  EscribirEnErroresLogin("Error en la autorización 1", usu, p)

        '        '    Dim clResul As New clResultado
        '        '    clResul.Codigo = -1
        '        '    clResul.Mensaje = "Error en la autorización" ' Usu: " & usu & " Pass: " & p & " Header: " & authHeader
        '        '    Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
        '        '    Throw fe

        '        '    Return False
        '        'Else
        '        Voy = "IncominMesHead"
        '        If EsFuncionDeAutenticacion(IncominMesHead) Then
        '            Return True
        '        Else
        '            '  EscribirEnErroresLogin("Error en la autorización", usu, p)


        '            Dim clResul As New clResultado
        '            clResul.Codigo = -1
        '            clResul.Mensaje = "Error en la autorización 1 " & authHeader
        '            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
        '            Throw fe
        '            Return False
        '        End If
        '        '  End If


        '    Catch ex As Exception
        '        Dim clResul As New clResultado
        '        clResul.Codigo = -1
        '        Try
        '            clResul.Mensaje = "Error en la autorización 2 " & authHeader & ex.Message & "IncominMesHead: " & IncominMesHead & "IncominAntes: " & IncominAntes
        '        Catch ex2 As Exception
        '            clResul.Mensaje = "Error en la autorización 3 " & authHeader & ex.Message
        '        End Try

        '        Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
        '        Throw fe
        '        Return False
        '    End Try



        '    ''No authorization header was provided, so challenge the client to provide before proceeding:

        '    'WebOperationContext.Current.OutgoingResponse.Headers.Add("WWW-Authenticate: Basic realm=""MyWCFService""")



        '    ''Throw an exception with the associated HTTP status code equivalent to HTTP status 401


        '    'Throw New WebFaultException(HttpStatusCode.Unauthorized)
        'End If

    End Function

    Private Function EsFuncionDeAutenticacion(Funcion) As Boolean

        '   Return False

        'EscribirEnControl("EsFuncionDeAutenticacion: " & Funcion)
        If Funcion.toupper = "PREVIOBAJA" OrElse Funcion.ToUpper = "ENCUESTACOMPLETADAWEBHOOK" OrElse Funcion.ToUpper = "VERPRUEBAWEBHOOK3" OrElse Funcion.ToUpper = "PRUEBAWEBHOOK" OrElse Funcion.ToUpper = "PRUEBAWEBHOOKPOST" OrElse Funcion.ToUpper = "VERPRUEBAWEBHOOK" OrElse Funcion.ToUpper = "FINENCUESTAS" OrElse Funcion.ToUpper = "ALTAPENDIENTEREGISTROAPP" OrElse Funcion.ToUpper = "PONEREMAILPENDIENTE" OrElse Funcion.ToUpper = "OBTENERTOKEN" OrElse Funcion.ToUpper = "CAMBIARRUTAALOCALHOST" OrElse Funcion.ToUpper = "CAMBIARRUTAAWSPORTALEMPLEADO" OrElse Funcion.ToUpper = "ALTAPENDIENTEREGISTRO" OrElse Funcion.ToUpper = "ALTACONSUMIDOR" OrElse Funcion.ToUpper = "VALIDAREMAIL" OrElse Funcion.ToUpper = "CAMBIARCONTRASENAFUERA_1" OrElse Funcion.ToUpper = "CAMBIARRUTAA172_26_1_9" OrElse Funcion.ToUpper = "CAMBIARRUTAA213_229_136_118" Then
            Return True
        Else
            Return False
        End If



    End Function


    Private Function EsFuncionDeAinia(Funcion) As Boolean

        '   Return False
        'ObtenerTokenConsumidorDesdeAinia
        'EscribirEnControl("EsFuncionDeAutenticacion: " & Funcion)
        'If Funcion.ToUpper = "OBTENERTOKENCONSUMIDORDESDEAINIA" OrElse Funcion.ToUpper = "ALTACONVERSACIONCHAT" OrElse Funcion.ToUpper = "OBTENERULITMOSCHATS" OrElse Funcion.ToUpper = "BUSCARCONSUMIDORCHAT" Then
        '    Return True
        'Else
        '    Return False
        'End If

        If Funcion.ToUpper = "ALTACONVERSACIONCHAT" OrElse Funcion.ToUpper = "OBTENERULITMOSCHATS" OrElse Funcion.ToUpper = "BUSCARCONSUMIDORCHAT" Then
            Return True
        Else
            Return False
        End If



    End Function

End Class



Module Funciones

    'Public Sub InsertarUltimoAcceso(Id As Integer)
    '    Dim Sel As String
    '    Dim bd As New BaseDatos

    '    Sel = "INSERT INTO AccesosConsumidores (Id, Fecha) VALUES (" & Id & ",GETDATE())"
    '    bd.Execute(Sel)

    'End Sub



    Public Function GetDistinctRecords(dt As DataTable, Columns As String()) As DataTable
        Dim dtUniqRecords As New DataTable()
        dtUniqRecords = dt.DefaultView.ToTable(True, Columns)
        Return dtUniqRecords
    End Function

    Public Function ObtenerFechaLunesSemana(Fecha As Date) As Date


        For i = 0 To 7
            If EsLunes(Fecha) Then
                Exit For
            Else
                Fecha = DateAdd(DateInterval.Day, -1, Fecha)
            End If
        Next
        Return Fecha

    End Function
    Private Function EsLunes(Fecha As Date) As Boolean

        If Fecha.ToString("ddd", New Globalization.CultureInfo("es-ES")).ToUpper = "LUN" Or Fecha.ToString("ddd", New Globalization.CultureInfo("es-ES")).ToUpper = "LU." Then
            Return True
        Else
            Return False
        End If

    End Function
    Public Function ObtenerIdUsuario() As Integer

        '   Return 1

        Dim authHeader = WebOperationContext.Current.IncomingRequest.Headers("Authorization")
        Dim svcCredentials As String()

        Try
            svcCredentials = System.Text.ASCIIEncoding.ASCII.GetString(Convert.FromBase64String(authHeader.Substring(6))).Split(":"c)
            Return CInt(svcCredentials(0))

        Catch ex As Exception
            Return 0
        End Try

    End Function

    Public Function ObtenerIdEmpresa() As Integer

        '   Return 1

        Dim authHeader = WebOperationContext.Current.IncomingRequest.Headers("Authorization")
        Dim svcCredentials As String()

        Try
            svcCredentials = System.Text.ASCIIEncoding.ASCII.GetString(Convert.FromBase64String(authHeader.Substring(6))).Split(":"c)
            Return CInt(svcCredentials(1))

        Catch ex As Exception
            Return ""
        End Try

    End Function


    Public Function ObtenerNumeroAleatorio(NumeroDeDigitos) As String

        Dim strRand As String = Nothing, r As New Random

        Dim Letras As String = ""
        Dim Numeros As String = ""

        For i = 0 To NumeroDeDigitos - 1
            'strRand &= Chr(Math.Round(r.Next(65, 90)))
            strRand &= Chr(Math.Round(r.Next(48, 57)))
        Next

        Numeros = strRand
        'strRand = ""

        'For i = 0 To 1
        '    strRand &= Chr(Math.Round(r.Next(65, 90)))
        '    'strRand &= Chr(Math.Round(r.Next(48, 57)))
        'Next

        'Letras = strRand



        Return Letras & Numeros



    End Function
    Public Function validar_Mail(ByVal sMail As String) As Boolean
        ' retorna true o false    

        Return System.Text.RegularExpressions.Regex.IsMatch(sMail,
                "^([\w-]+\.)*?[\w-]+@[\w-]+\.([\w-]+\.)*?[\w]+$")
    End Function
    Public Function EnviarCorreoConCuentaConfiguradaConImagen(ByVal Origen As String, ByVal Destino As String, Optional ByVal Adjuntos As String = "", Optional ByVal Asunto As String = "", Optional ByVal Texto As String = "", Optional ByVal NombreAMostrar As String = "", Optional ByVal MostrarPantallaTexto As Boolean = False, Optional ByVal AnadirmeEnCopiaOculta As Boolean = False) As Boolean


        Dim exito As Boolean = True

        Dim lLEGO As String = ""

        Try

            If Destino.Trim = "" Then
                Return False
            End If

            Dim smtp As New System.Net.Mail.SmtpClient
            Dim msg As New System.Net.Mail.MailMessage

            ConfigurarEmailEnvio()


            If Origen = "" Then
                Origen = clEmailEnvios.Email
            End If

            msg.Subject = Asunto
            '  msg.Body = Texto



            Dim plainView As AlternateView = AlternateView.CreateAlternateViewFromString(Texto, Nothing, "text/plain")

            Dim ImagenGoogle As String = "<div style=""background-image: src=cid:enlaceGooglePlayPeq; background-repeat:no-repeat; width:400px; height:50px; z-index:1; />   <br><br>  <table><tr><td>&nbsp <a href=""http://www.megustaprobarcosas.com/blog/consumolab-mobile-tu-nueva-aplicacion-para-dispositivos-moviles/"" target=""_blank""> <img src=cid:enlaceBlog border=""0"" height=""50px"" /></a></td>  <td>  <a href=""https://play.google.com/store/apps/details?id=com.cdata.consumolab&hl=es"" target=""_blank""> <img src=cid:enlaceGoogle border=""0""  height=""50px"" /></a>  </td></tr></table>    </div>"

            'background-image:url(cid:BackgroundImage)


            'then we create the Html part
            'to embed images, we need to use the prefix 'cid' in the img src value
            'the cid value will map to the Content-Id of a Linked resource.
            'thus <img src='cid:companylogo'> will map to a LinkedResource with a ContentId of 'companylogo'
            '  Dim htmlView As AlternateView = AlternateView.CreateAlternateViewFromString("Here is an embedded image.<img src=cid:companylogo>", Nothing, "text/html")


            Texto = New Text.RegularExpressions.Regex("\n\r").Replace(Texto, "<br />")
            Texto = New Text.RegularExpressions.Regex("\n").Replace(Texto, "<br />")
            Texto = New Text.RegularExpressions.Regex("\r").Replace(Texto, "<br />")


            Texto = Replace(Texto, "<br /><br /><br /><br /><br /><br />", "<br /><br /><br /><br />")
            Texto = Replace(Texto, "<br /><br />Muchas gracias", "<br />Muchas gracias")

            'Dim htmlView As AlternateView = AlternateView.CreateAlternateViewFromString(Texto & "<br /><br /> <b> Descárgate nuestra app</b> <br /><br />" & ImagenGoogle, Nothing, "text/html")
            'lLEGO = "LOGO"
            'Dim logo As LinkedResource
            'logo = New LinkedResource(System.Web.Hosting.HostingEnvironment.MapPath("~/img/enlaceBlog.png"))
            'lLEGO = "LOGO2"
            'logo.ContentId = "enlaceBlog"
            ''add the LinkedResource to the appropriate view
            'lLEGO = "LOGO3"
            'htmlView.LinkedResources.Add(logo)

            'lLEGO = "LOGO4"

            'logo = New LinkedResource(System.Web.Hosting.HostingEnvironment.MapPath("~/img/enlaceGoogle.png"))
            ''  logo = New LinkedResource("D:\enlaceGoogle.png")
            'logo.ContentId = "enlaceGoogle"
            ''add the LinkedResource to the appropriate view
            'htmlView.LinkedResources.Add(logo)


            'add the views
            msg.AlternateViews.Add(plainView)
            ' msg.AlternateViews.Add(htmlView)


            lLEGO = "ReplyToList"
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
            '     msg.IsBodyHtml = False
            'Miramos si tiene algún fichero adjunto
            If Adjuntos <> "" Then
                'Metemos todos los adjuntos
                Dim adjtos() As String
                adjtos = Split(Adjuntos, ";")
                For i = 0 To adjtos.Length - 1
                    msg.Attachments.Add((New System.Net.Mail.Attachment(adjtos(i))))
                Next
            End If
            smtp.Host = clEmailEnvios.smtp
            smtp.Port = clEmailEnvios.Puerto

            'si hace falta
            smtp.EnableSsl = clEmailEnvios.SSL

            'smtp.UseDefaultCredentials = False
            smtp.Credentials = New System.Net.NetworkCredential(clEmailEnvios.Usuario, clEmailEnvios.Pass)
            lLEGO = "Send"
            Try
                smtp.Send(msg)
            Catch ex As System.Net.WebException
                EnviarCorreoConCuentaConfigurada("", "josecifre@tresbits.es", "", "Error 1 wsAConsumer", "Destinatario: " & Destino & vbCrLf & "Texto Original: " & Texto & vbCrLf & ex.Message & " llEGO " & lLEGO, "")
                '  EscribeLog(ex.Message, EventLogEntryType.Error, 1)
                exito = False
            Catch ex As Exception
                'EscribeLog(ex.Message, EventLogEntryType.Error, 1)
                EnviarCorreoConCuentaConfigurada("", "josecifre@tresbits.es", "", "Error 2 wsAConsumer", "Destinatario: " & Destino & vbCrLf & "Texto Original: " & Texto & vbCrLf & ex.Message & " llEGO " & lLEGO, "")
                exito = False

            End Try
        Catch ex As Exception
            EnviarCorreoConCuentaConfigurada("", "josecifre@tresbits.es", "", "Error 3 wsAConsumer", "Destinatario: " & Destino & vbCrLf & "Texto Original: " & Texto & vbCrLf & ex.Message & " llEGO " & lLEGO, "")
            Return False
        End Try
        Return exito
    End Function
    Public Sub Configurar()

        clVariables.CadenaConexion = ConfigurationManager.ConnectionStrings("ConexionBD").ConnectionString

        '27/08/16
        'comento pq no se si es necesario
        'If clVariables.CadenaConexion2 = String.Empty Then
        '    clVariables.CadenaConexion2 = ConfigurationManager.ConnectionStrings("ConexionBDCOMUNES").ConnectionString

        '    Dim Sel As String
        '    Dim bdComu As New BaseDatos(2)
        '    Dim bdTrabajoEW As String


        '    Sel = "SELECT LTRIM(RTRIM(ruta)) FROM Ejercici WHERE [any] = (SELECT MAX([any]) FROM Ejercici )"
        '    bdTrabajoEW = bdComu.Execute(Sel, False, "")

        '    Dim bdTrabajoComu As String = bdComu.cn.Database
        '    clVariables.CadenaConexion1 = Replace(clVariables.CadenaConexion2, bdTrabajoComu, bdTrabajoEW)

        'End If


    End Sub
    Public Function pf_ReplaceTrueFalse(ByVal cadena As Boolean) As Integer
        If cadena Then
            Return 1
        Else
            Return 0
        End If
    End Function
    Public Function pf_ReplaceComillas(ByVal cadena As String) As String
        pf_ReplaceComillas = Replace(cadena, "'", "''")
    End Function
    Public Function ReplacePuntos(ByVal Sentencia As String) As String
        Return Replace(Sentencia, ",", ".")
    End Function
    Public Function ComprobarYCrearCarpetas(ByVal Directorio As String, Optional ByVal AñadirDirectoryPath As Boolean = False) As String
        If AñadirDirectoryPath Then
            Directorio = clVariables.RutaServidor & "\" & Directorio
        End If
        If Not IO.Directory.Exists(Directorio) Then
            '   EscribirEnControl("voy a crear: " & Directorio)
            IO.Directory.CreateDirectory(Directorio)
            '   EscribirEnControl("he creaod: " & Directorio)
        End If
        Return Directorio
    End Function
    Public Sub EscribirEnControl(Texto As String, Optional DesdeDonde As String = "", Optional Dispositivo As String = "")


        Dim bd As BaseDatos

        Try
            Configurar()
            bd = New BaseDatos
            Dim Sel As String = "INSERT INTO control (Fecha, Descripcion, DesdeDonde, Dispositivo) VALUES ( GETDATE(), '" & pf_ReplaceComillas(Texto) & "','" & DesdeDonde & "','" & Dispositivo & "')"
            bd.Execute(Sel)
            bd.cn.Close()

        Catch ex As Exception

            Try
                If bd.cn.State = ConnectionState.Open Then
                    bd.cn.Close()
                End If

            Catch ex2 As Exception

            End Try

        End Try

    End Sub
    Public Sub EscribirEnErroresLogin(Texto As String, usu As String, pass As String)


        Dim bd As BaseDatos

        Try

            bd = New BaseDatos
            Dim Sel As String = "INSERT INTO  ErroresLogin (Fecha,Mensaje,Usu,Pass) VALUES ( GETDATE(), '" & pf_ReplaceComillas(Texto) & "','" & usu & "','" & pass & "')"
            bd.Execute(Sel)
            bd.cn.Close()

        Catch ex As Exception

            Try
                If bd.cn.State = ConnectionState.Open Then
                    bd.cn.Close()
                End If

            Catch ex2 As Exception

            End Try

        End Try

    End Sub
    Public Sub EscribeLog(ByVal Mensaje As String, Optional ByVal Tipo As System.Diagnostics.EventLogEntryType = EventLogEntryType.Information, Optional ByVal EventID As Integer = 0)

        'Try
        '    If Not EventLog.SourceExists("wsAConsumer") Then
        '        EventLog.CreateEventSource("wsAConsumer", "wsPortalEmpleadoLog")
        '    End If
        '    Dim myLog As New EventLog
        '    myLog.Source = "wsAConsumer"
        '    myLog.WriteEntry(Mensaje, Tipo, EventID)
        'Catch ex As Exception

        'End Try

        Try
            EnviarCorreoConCuentaConfigurada("", "josecifre@tresbits.es", "", "Error en wsAConsumer", Mensaje, "wsAConsumer")

        Catch ex As Exception

        End Try
    End Sub
    Public Function ObtenerNombreFuncion(Optional NumeroFuncion As Integer = 1) As String


        Dim NombreFuncion As String = ""
        Try
            Dim st As New System.Diagnostics.StackTrace()
            NombreFuncion = st.GetFrame(NumeroFuncion).GetMethod().Name
            '   EscribirEnControl("NombreFuncion: " & NombreFuncion)
        Catch ex As Exception
            NombreFuncion = ""
            '  EscribirEnControl("Error NombreFuncion: " & NombreFuncion)
        End Try

        Return NombreFuncion

    End Function
    Public Function GenerarPass() As String

        Dim s As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789"
        Dim r As New Random
        Dim sb As New System.Text.StringBuilder
        For i As Integer = 1 To 8
            Dim idx As Integer = r.Next(0, 35)
            sb.Append(s.Substring(idx, 1))
        Next

        Return sb.ToString

    End Function

    Public Function ValidarCuentaBancaria(ByVal NumeroCuenta As String) As Boolean
        If NumeroCuenta.Trim = "" Then
            Return True
        End If

        NumeroCuenta = Replace(NumeroCuenta, "-", "")
        'largo de la cuenta
        If (NumeroCuenta.Length <> 24) Then Return False

        ' Extraigo el dígito de control.
        '
        Dim dc As String = NumeroCuenta.Substring(12, 2)

        ' Del número de cuenta, obtengo otro sin el dígito de control.
        Dim numero1 As String = NumeroCuenta.Substring(4, 8) & NumeroCuenta.Substring(14, 10)
        'numero1.Remove(12, 2)
        ' Obtengo el dígito de control verdadero.
        '
        Dim dcTemp As String = GetDCCuentaBancaria(numero1)
        If dc <> dcTemp Then Return False

        Dim cuenta As String = NumeroCuenta.Substring(4, 20)
        cuenta &= CStr(Asc(NumeroCuenta.Substring(0, 1)) - 55) & CStr(Asc(NumeroCuenta.Substring(1, 1)) - 55) & NumeroCuenta.Substring(2, 2)

        If CDec(cuenta) Mod 97 = 1 Then Return True

        Return False
    End Function
    Public Function GetDCCuentaBancaria(ByVal NumeroCuenta As String) As String


        ' largo 

        If (NumeroCuenta.Length <> 18) Then
            Return Nothing
        Else
            Dim ch As Char
            For Each ch In NumeroCuenta
                If (Not Char.IsNumber(ch)) Then Return Nothing
            Next
        End If

        Dim cociente1, cociente2, resto1, resto2 As Integer
        Dim sucursal, cuenta, dc1, dc2 As String
        Dim suma1, suma2, n As Integer

        ' Matriz que contiene los pesos utilizados en el
        ' algoritmo de cálculo de los dos dígitos de control.
        '
        Dim pesos() As Integer = {6, 3, 7, 9, 10, 5, 8, 4, 2, 1}

        sucursal = NumeroCuenta.Substring(0, 8)
        cuenta = NumeroCuenta.Substring(8, 10)

        ' Obtengo el primer dígito de control que verificará
        ' los códigos de Entidad y Oficina.
        '
        For n = 7 To 0 Step -1
            suma1 = suma1 + Convert.ToInt32(sucursal.Substring(n, 1)) * pesos(7 - n)
        Next

        ' Calculamos el cociente de dividir el resultado
        ' de la suma entre 11.
        '
        cociente1 = suma1 \ 11 ' Nos da un resultado entero.

        ' Calculo el resto de la división. Para ello,
        ' en LUGAR de utilizar el operador Mod, utilizo
        ' la fórmula para obtener el resto de la división.
        '
        resto1 = suma1 - (11 * cociente1)

        dc1 = (11 - resto1).ToString

        Select Case dc1
            Case "11"
                dc1 = "0"
            Case "10"
                dc1 = "1"
        End Select

        ' Ahora obtengo el segundo dígíto, que verificará
        ' el número de cuenta de cliente.
        '
        For n = 9 To 0 Step -1
            suma2 = suma2 + Convert.ToInt32(cuenta.Substring(n, 1)) * pesos(9 - n)
        Next

        ' Calculamos el cociente de dividir el resultado
        ' de la suma entre 11.
        '
        cociente2 = suma2 \ 11 ' Nos da un resultado entero

        ' Calculo el resto de la división. Para ello,
        ' en LUGAR de utilizar el operador Mod, utilizo
        ' la fórmula para obtener el resto de la división.
        '
        resto2 = suma2 - (11 * cociente2)

        dc2 = (11 - resto2).ToString

        Select Case dc2
            Case "11"
                dc2 = "0"
            Case "10"
                dc2 = "1"
        End Select

        ' Devuelvo el dígito de control.
        '
        Return dc1 & dc2

    End Function
End Module
