Imports Microsoft.VisualBasic
Imports System
Imports System.Data.SqlClient


Namespace FuncionesGenerales


   

    Public Class FicheroIni

        ' Leer una clave de un fichero INI
        Private Declare Function GetPrivateProfileString Lib "kernel32" Alias "GetPrivateProfileStringA" (ByVal lpApplicationName As String, ByVal lpKeyName As String, ByVal lpDefault As String, ByVal lpReturnedString As String, ByVal nSize As Integer, ByVal lpFileName As String) As Integer
        ' Escribir una clave de un fichero INI (también para borrar claves y secciones)
        Private Declare Function WritePrivateProfileString Lib "kernel32" Alias "WritePrivateProfileStringA" (ByVal lpApplicationName As String, ByVal lpKeyName As String, ByVal lpString As String, ByVal lpFileName As String) As Integer

        Public Shared Function Leer(ByVal sFileName As String, ByVal sSection As String, ByVal sKeyName As String, Optional ByVal sDefault As String = "") As String
            '--------------------------------------------------------------------------
            ' Devuelve el valor de una clave de un fichero INI
            ' Los parámetros son:
            '   sFileName   El fichero INI
            '   sSection    La sección de la que se quiere leer
            '   sKeyName    Clave
            '   sDefault    Valor opcional que devolverá si no se encuentra la clave
            '--------------------------------------------------------------------------
            Dim ret As Integer
            Dim sRetVal As String
            '
            sRetVal = New String(Chr(0), 3000)
            '
            ret = GetPrivateProfileString(sSection, sKeyName, sDefault, sRetVal, Len(sRetVal), sFileName)
            If ret = 0 Then
                Return sDefault
            Else
                Return Left(sRetVal, ret)
            End If
        End Function

        Public Shared Sub Escribir(ByVal sFileName As String, ByVal sSection As String, ByVal sKeyName As String, ByVal sValue As String)
            '--------------------------------------------------------------------------
            ' Guarda los datos de configuración
            ' Los parámetros son los mismos que en LeerIni
            ' Siendo sValue el valor a guardar
            '
            Call WritePrivateProfileString(sSection, sKeyName, sValue, sFileName)
        End Sub

    End Class

    Public Class Funciones

        Public Shared Function EnviarCorreo(ByVal Origen As String, ByVal Destino As String, Optional ByVal Adjuntos As String = "", Optional ByVal Asunto As String = "", Optional ByVal Texto As String = "", Optional ByVal NombreAMostrar As String = "", Optional ByVal MostrarPantallaTexto As Boolean = False, Optional ByVal AnadirmeEnCopiaOculta As Boolean = False) As Boolean


            Dim exito As Boolean = True

            Try
                'rellenar con los datos correctos
                Dim puerto As Integer = 587
                Dim clave As String = "in1234#TB"
                Dim usuario As String = "noreply@nekenapp.com"
                Dim smtpleido As String = "mail.nekenapp.com"
                Dim SSL As Boolean = False




                'Dim Origen As String
                'Dim Destino As String = EmailDestino 'Recogemos el valor introducido
                Dim smtp As New System.Net.Mail.SmtpClient
                Dim msg As New System.Net.Mail.MailMessage

                'Dim bd As New BaseDatos
                'Dim dtr As SqlDataReader
                'Dim sel As String = "SELECT * FROM EmailConfiguracion WHERE Tipo = 'CDATA MOBILE'"
                'dtr = bd.ExecuteReader(sel)
                'If dtr.HasRows Then
                '    While dtr.Read
                'puerto = dtr("Puerto")
                'clave = dtr("Contrasena")
                'smtpleido = dtr("SMTP")
                'usuario = dtr("Usuario")
                'SSL = dtr("SSL")
                'NombreAMostrar = dtr("NombreMostrar")
                'If Origen = "" Then
                '    Origen = dtr("Email")
                'End If

                '    End While
                'End If
                'dtr = Nothing


                'puerto = 25
                'clave = ""
                'smtpleido = "172.26.1.15"
                'usuario = "convocatoriaonline@consumolab.es"
                'SSL = False

                'If NombreAMostrar = "" Then
                '    NombreAMostrar = "Notificación smallBIOGAS"
                'End If

                msg.Subject = Asunto
                msg.Body = Texto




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


        Public Shared Sub BorrarContenidoCarpeta(ByVal Carpeta As String, Optional ByVal BorrarCarpetaTambien As Boolean = False)
            Dim Archivos() As String
            Dim Archivo As String

            Archivos = System.IO.Directory.GetFiles(Carpeta, "*.*")
            For Each Archivo In Archivos
                System.IO.File.Delete(Archivo)
            Next

            If BorrarCarpetaTambien Then
                System.IO.Directory.Delete(Carpeta)
            End If


        End Sub



        Public Shared Sub Configurar()
            If clVariables.CadenaConexion = String.Empty Then
                clVariables.CadenaConexion = ConfigurationManager.ConnectionStrings("ConexionBD").ConnectionString
            End If
        End Sub




        Public Shared Function pf_ReplaceComillas(ByVal cadena As String) As String
            pf_ReplaceComillas = Replace(cadena, "'", "''")
        End Function



        Public Shared Function pf_ReplaceTrueFalse(ByVal cadena As Boolean) As Byte
            If cadena Then
                Return 1
            Else
                Return 0
            End If
        End Function

        Public Shared Function ComprobarYCrearCarpetas(ByVal Directorio As String, Optional ByVal AñadirDirectoryPath As Boolean = False) As String
            If AñadirDirectoryPath Then
                Directorio = clVariables.RutaServidor & "\" & Directorio
            End If
            If Not IO.Directory.Exists(Directorio) Then
                IO.Directory.CreateDirectory(Directorio)
            End If
            Return Directorio
        End Function

        Public Shared Function ReplacePuntos(ByVal Sentencia As String) As String
            Return Replace(Sentencia, ",", ".")
        End Function

        Public Shared Function Redondear(ByVal txt As String, Optional ByVal NumDecimales As Integer = 2)
            If Not IsNumeric(txt) Then
                Return 0
            End If
            Return Math.Round(CDbl(txt), NumDecimales)
        End Function


        Public Shared Function ReplaceNIFCIFClientes(ByVal NIFCIF As String) As String
            NIFCIF = Replace(NIFCIF, ",", "")
            NIFCIF = Replace(NIFCIF, "-", "")
            NIFCIF = Replace(NIFCIF, ".", "")
            NIFCIF = Replace(NIFCIF, " ", "")
            If NIFCIF Is Nothing Then
                Return ""
            Else
                Return (NIFCIF)
            End If

        End Function

         

        Public Function validar_Mail(ByVal sMail As String) As Boolean
            ' retorna true o false    
            Return System.Text.RegularExpressions.Regex.IsMatch(sMail, _
                    "^([\w-]+\.)*?[\w-]+@[\w-]+\.([\w-]+\.)*?[\w]+$")
        End Function
        Public Function DevuelveTablaFiltrada(ByVal dt As DataTable, ByVal Filtro As String, Optional ByVal sort As String = "") As DataTable

            Dim rows As DataRow()
            Dim dtNew As DataTable

            ' Nos quedamos con las filas filtradas y ordenadas
            rows = dt.Select(Filtro, sort)

            'Vamos a meterlas en un nuevo dt
            ' Para ello, 1) Copiamos la estructura 2) Lo rellenamos con las filas
            dtNew = dt.Clone()
            For Each dr As DataRow In rows
                dtNew.ImportRow(dr)
            Next
            ' Devolvemos un dt con el filtro
            Return dtNew
        End Function

        Public Shared Function EnviarCorreoConCuentaConfigurada(ByVal Origen As String, ByVal Destino As String, Optional ByVal Adjuntos As String = "", Optional ByVal Asunto As String = "", Optional ByVal Texto As String = "", Optional ByVal NombreAMostrar As String = "", Optional ByVal MostrarPantallaTexto As Boolean = False, Optional ByVal AnadirmeEnCopiaOculta As Boolean = False) As Boolean


            Dim exito As Boolean = True

            Try

                Dim puerto As Integer
                Dim clave As String
                Dim usuario As String
                Dim smtpleido As String
                Dim SSL As Boolean
                'Dim Origen As String
                'Dim Destino As String = EmailDestino 'Recogemos el valor introducido
                Dim smtp As New System.Net.Mail.SmtpClient
                Dim msg As New System.Net.Mail.MailMessage

                Dim bd As New BaseDatos
                Dim dtr As SqlDataReader
                Dim sel As String = "SELECT * FROM EmailConfiguracion WHERE Tipo = 'CDATA MOBILE'"
                dtr = bd.ExecuteReader(sel)
                If dtr.HasRows Then
                    While dtr.Read
                        puerto = dtr("Puerto")
                        clave = dtr("Contrasena")
                        smtpleido = dtr("SMTP")
                        usuario = dtr("Usuario")
                        SSL = dtr("SSL")
                        NombreAMostrar = dtr("NombreMostrar")
                        If Origen = "" Then
                            Origen = dtr("Email")
                        End If

                    End While
                End If
                dtr = Nothing

                	 
                'puerto = 25
                'clave = ""
                'smtpleido = "172.26.1.15"
                'usuario = "convocatoriaonline@consumolab.es"
                'SSL = False

                If NombreAMostrar = "" Then
                    NombreAMostrar = "Notificación ConsumoLab"
                End If

                msg.Subject = Asunto
                msg.Body = Texto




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


        Public Shared Function ObtenerNumeroAleatorio() As String

            Dim strRand As String = Nothing, r As New Random

            Dim Letras As String = ""
            Dim Numeros As String = ""

            For i = 0 To 5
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
         

        Public Shared Sub MostrarTiempo(Optional Texto As String = "")

            Try
                Dim fin As DateTime
                Dim totalMin As String
                Dim total As TimeSpan

                fin = DateTime.Now
                total = New TimeSpan(fin.Ticks - GL_InicioTiempo.Ticks)
                totalMin = total.Hours.ToString("00") & ":" & total.Minutes.ToString("00") & ":" & total.Seconds.ToString("00") & ":" & total.Milliseconds.ToString("000")

                If Texto <> "" Then
                    Texto = Texto & " " & totalMin
                Else
                    Texto = totalMin
                End If

                Funciones.EscribirEnControl(Texto, "WS")

            Catch ex As Exception
                Funciones.EscribirEnControl("peto en MostrarTiempo", "WS")
            End Try


        End Sub


        Public Shared Sub EscribirEnControl(Texto As String, Optional DesdeDonde As String = "", Optional Dispositivo As String = "")

            Dim bd As BaseDatos

            Try
                FuncionesGenerales.Funciones.Configurar()
                bd = New BaseDatos
                Dim Sel As String = "INSERT INTO control (Fecha, Descripcion, DesdeDonde, Dispositivo) VALUES ( GETDATE(), '" & FuncionesGenerales.Funciones.pf_ReplaceComillas(Texto) & "','" & DesdeDonde & "','" & Dispositivo & "')"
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

        Public Shared Function ObtenerNombreFuncion() As String

            Dim NombreFuncion As String = ""
            Try
                Dim st As New System.Diagnostics.StackTrace()
                NombreFuncion = st.GetFrame(1).GetMethod().Name
                '   FuncionesGenerales.Funciones.EscribirEnControl("NombreFuncion: " & NombreFuncion)
            Catch ex As Exception
                NombreFuncion = ""
                '  FuncionesGenerales.Funciones.EscribirEnControl("Error NombreFuncion: " & NombreFuncion)
            End Try

            Return NombreFuncion

        End Function
    End Class





End Namespace