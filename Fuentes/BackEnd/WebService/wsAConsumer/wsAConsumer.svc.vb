' NOTA: puede usar el comando "Cambiar nombre" del menú contextual para cambiar el nombre de clase "wsAConsumer.vb" en el código, en svc y en el archivo de configuración.

Imports System.Data.SqlClient

Imports System.Net
Imports System.ServiceModel.Activation

<AspNetCompatibilityRequirements(RequirementsMode:=AspNetCompatibilityRequirementsMode.Allowed)>
Public Class wsAConsumer
    Implements IwsAConsumer

    Dim ColorNegro As String = "#000000"
    Dim ColorRojo As String = "#BD0404"
    Dim ColorAzul As String = "#3528ED"
    Dim ColorVerde As String = "#007F40"
    'Dim ColorBlanquete As String = "#F5FCFA"
    Dim ColorBlanquete As String = "#88DFF7"

    Public Sub New()
    End Sub

#Region "Pruebas"
    Public Function GetData(ByVal value As Integer) As String Implements IwsAConsumer.GetData
        Return String.Format("You entered: {0}", value)
    End Function

    Public Function GetDataUsingDataContract(ByVal composite As CompositeType) As CompositeType Implements IwsAConsumer.GetDataUsingDataContract
        If composite Is Nothing Then
            Throw New ArgumentNullException("composite")
        End If
        If composite.BoolValue Then
            composite.StringValue &= "Suffix"
        End If
        Return composite
    End Function


    'Public Function PruebaWebHook(ByVal DatoFinEncuesta As clFinEncuesta) As clResultado Implements IwsAConsumer.PruebaWebHook


    '    Dim clResul As New clResultado
    '    Dim sel As String = String.Empty

    '    Dim bd As BaseDatos

    '    Try
    '        Configurar()
    '        bd = New BaseDatos

    '        sel = "INSERT INTO PruebaWebHook (Texto) VALUES ('" & pf_ReplaceComillas(DatoFinEncuesta.survey_id.ToString) & "')"
    '        bd.Execute(sel)

    '        clResul.Mensaje = ""
    '        clResul.Codigo = 0


    '        Return clResul



    '    Catch ex As Exception

    '        Dim NombreFuncion As String = ObtenerNombreFuncion()

    '        EscribirEnControl("Error " & NombreFuncion & ": " & sel & " " & ex.Message)

    '        clResul.Codigo = GL_CodigoErrorGeneral
    '        clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

    '        EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

    '        Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
    '        Throw fe

    '    End Try





    'End Function

    Public Function PruebaWebHook(ByVal survey_id As String, ByVal user_id As String) As clResultado Implements IwsAConsumer.PruebaWebHook


        Dim clResul As New clResultado
        Dim sel As String = String.Empty

        Dim bd As BaseDatos

        Try
            Configurar()
            bd = New BaseDatos

            sel = "INSERT INTO PruebaWebHook (Texto) VALUES ('" & pf_ReplaceComillas(survey_id) & "')"
            bd.Execute(sel)

            clResul.Mensaje = ""
            clResul.Codigo = 0


            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel & " " & ex.Message)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try





    End Function

    Public Function PruebaWebHookPOST(ByVal FinEncuesta As clFinEncuesta) As clResultado Implements IwsAConsumer.PruebaWebHookPOST


        Dim clResul As New clResultado
        Dim sel As String = String.Empty

        Dim bd As BaseDatos

        Try
            Configurar()
            bd = New BaseDatos

            sel = "INSERT INTO PruebaWebHook (Texto) VALUES ('" & pf_ReplaceComillas(FinEncuesta.survey_id) & "')"
            bd.Execute(sel)

            clResul.Mensaje = ""
            clResul.Codigo = 0


            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel & " " & ex.Message)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try





    End Function

    Public Function EncuestaCompletadaWebHook(ByVal FinEncuesta As clFinEncuesta) As clResultado Implements IwsAConsumer.EncuestaCompletadaWebHook

        Dim clResul As New clResultado
        Dim sel As String = String.Empty

        Dim bd As BaseDatos

        If IsNothing(FinEncuesta.survey_id) Then
            FinEncuesta.survey_id = 0
        End If
        If IsNothing(FinEncuesta.collector_id) Then
            FinEncuesta.collector_id = 0
        End If

        If IsNothing(FinEncuesta.recipient_id) Then
            FinEncuesta.recipient_id = -1
        End If

        If IsNothing(FinEncuesta.respondent_id) Then
            FinEncuesta.respondent_id = -2
        End If

        Try
            Configurar()
            bd = New BaseDatos

            sel = "INSERT INTO EncuestaCompletadaWebHook (survey_id,collector_id,recipient_id,respondent_id,CompletadaOK,Aleatorio,Fecha) VALUES (" &
                "'" & FinEncuesta.survey_id & "'" &
                ", '" & FinEncuesta.collector_id & "'" &
                ", '" & FinEncuesta.recipient_id & "'" &
                ", '" & FinEncuesta.respondent_id & "'" &
                ", " & pf_ReplaceTrueFalse(FinEncuesta.completado) &
                ",''" &
                ",GETDATE() " &
                " )"

            EscribirEnControl("SEl EncuestaCompletadaWebHook: " & sel)
            bd.Execute(sel)

            clResul.Mensaje = ""
            clResul.Codigo = 0

            Return clResul

        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel & " " & ex.Message)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try





    End Function
    Public Function VerPruebaWebHook() As List(Of clVerPruebasWebHook) Implements IwsAConsumer.VerPruebaWebHook

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        '  Dim IdUsuarioAccede As Integer

        Try

            '  IdUsuarioAccede = ObtenerIdUsuario()


            bd = New BaseDatos
            Dim Mensajes As New List(Of String)

            Dim dtr As SqlClient.SqlDataReader



            sel = "SELECT * FROM PruebaWebHook ORDER BY Fecha DESC"
            dtr = bd.ExecuteReader(sel)


            Dim Res As New List(Of clVerPruebasWebHook)

            If dtr.HasRows Then
                While dtr.Read

                    Dim Re As New clVerPruebasWebHook

                    Re.Texto = dtr("Texto")
                    If IsDBNull(dtr("Fecha")) Then
                        Re.Fecha = ""
                    Else
                        Re.Fecha = Microsoft.VisualBasic.Format(dtr("Fecha"), "dd/MM/yyyy HH:mm:ss")
                    End If


                    Res.Add(Re)

                End While
            End If

            dtr.Close()


            Return Res



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function



    Public Function VerPruebaWebHook2() As HttpStatusCode Implements IwsAConsumer.VerPruebaWebHook2

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        '  Dim IdUsuarioAccede As Integer

        Try

            '  IdUsuarioAccede = ObtenerIdUsuario()


            bd = New BaseDatos
            Dim Mensajes As New List(Of String)

            Dim dtr As SqlClient.SqlDataReader



            sel = "SELECT * FROM PruebaWebHook ORDER BY Fecha DESC"
            dtr = bd.ExecuteReader(sel)


            Dim Res As New List(Of clVerPruebasWebHook)

            If dtr.HasRows Then
                While dtr.Read

                    Dim Re As New clVerPruebasWebHook

                    Re.Texto = dtr("Texto")
                    If IsDBNull(dtr("Fecha")) Then
                        Re.Fecha = ""
                    Else
                        Re.Fecha = Microsoft.VisualBasic.Format(dtr("Fecha"), "dd/MM/yyyy HH:mm:ss")
                    End If


                    Res.Add(Re)

                End While
            End If

            dtr.Close()

            Return HttpStatusCode.OK


        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function

    Public Function VerPruebaWebHook3() As HttpStatusCode Implements IwsAConsumer.VerPruebaWebHook3

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        '  Dim IdUsuarioAccede As Integer

        Try

            '  IdUsuarioAccede = ObtenerIdUsuario()


            bd = New BaseDatos
            Dim Mensajes As New List(Of String)

            Dim dtr As SqlClient.SqlDataReader



            sel = "SELECT * FROM PruebaWebHook ORDER BY Fecha DESC"
            dtr = bd.ExecuteReader(sel)


            Dim Res As New List(Of clVerPruebasWebHook)

            If dtr.HasRows Then
                While dtr.Read

                    Dim Re As New clVerPruebasWebHook

                    Re.Texto = dtr("Texto")
                    If IsDBNull(dtr("Fecha")) Then
                        Re.Fecha = ""
                    Else
                        Re.Fecha = Microsoft.VisualBasic.Format(dtr("Fecha"), "dd/MM/yyyy HH:mm:ss")
                    End If


                    Res.Add(Re)

                End While
            End If

            dtr.Close()

            Return HttpStatusCode.OK


        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function
#End Region

#Region "Chat"

    Public Function AltaConversacionChat(ByVal InfoConversacionChat As clInfoConversacionChat) As clResultado Implements IwsAConsumer.AltaConversacionChat


        Dim clResul As New clResultado
        Dim sel As String = String.Empty


        Dim bd As BaseDatos

        Try
            Configurar()
            bd = New BaseDatos

            sel = "DELETE FROM ChatUltimasConversaciones WHERE ContadorConsumidor = " & InfoConversacionChat.ContadorConsumidor
            bd.Execute(sel,,, False)

            sel = "INSERT INTO ChatUltimasConversaciones (ContadorConsumidor,NombreConsumidor,Fecha) VALUES (" & InfoConversacionChat.ContadorConsumidor & ", '" & pf_ReplaceComillas(InfoConversacionChat.NombreConsumidor) & "', GETDATE())"
            bd.Execute(sel,,, False)

            bd.CerrarBD()


            clResul.Codigo = 0
            clResul.Mensaje = ""

            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try





    End Function

    Public Function ObtenerUlitmosChats() As List(Of clInfoConversacionChat) Implements IwsAConsumer.ObtenerUlitmosChats

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        Dim IdUsuarioAccede As Integer

        Try



            IdUsuarioAccede = ObtenerIdUsuario()
            bd = New BaseDatos


            sel = "SELECT TOP 10 ContadorConsumidor,NombreConsumidor  " &
                " FROM ChatUltimasConversaciones " &
                " ORDER BY Fecha DESC    "

            Dim dtr As SqlDataReader

            Dim Lista As New List(Of clInfoConversacionChat)
            dtr = bd.ExecuteReader(sel)

            If dtr.HasRows Then
                While dtr.Read()
                    Dim Dato As New clInfoConversacionChat

                    Dato.ContadorConsumidor = dtr("ContadorConsumidor")
                    Dato.NombreConsumidor = dtr("NombreConsumidor")

                    Lista.Add(Dato)
                End While

            End If

            dtr.Close()



            Return Lista



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try



    End Function

    Public Function BuscarConsumidorChat(TextoBusqueda As String) As List(Of clInfoConversacionChat) Implements IwsAConsumer.BuscarConsumidorChat

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        Dim IdUsuarioAccede As Integer

        Try



            IdUsuarioAccede = ObtenerIdUsuario()
            bd = New BaseDatos


            'sel = "SELECT TOP 100 Contador as ContadorConsumidor,Nombre as NombreConsumidor  " &
            '    " FROM Consumidores " &
            '    " WHERE Nombre LIKE '%" & pf_ReplaceComillas(TextoBusqueda) & "%' AND Baja = 0" &
            '    " ORDER BY Nombre"

            sel = "SELECT TOP 100 Contador as ContadorConsumidor,Nombre + ' ' + Apellido1 + ' ' + Apellido2 as NombreConsumidor  " &
                " FROM Consumidores " &
                " WHERE Nombre + ' ' + Apellido1 + ' ' + Apellido2 LIKE '%" & pf_ReplaceComillas(TextoBusqueda) & "%' AND Baja = 0" &
                " ORDER BY Nombre,Apellido1,Apellido2"

            Dim dtr As SqlDataReader

            Dim Lista As New List(Of clInfoConversacionChat)
            dtr = bd.ExecuteReader(sel)

            If dtr.HasRows Then
                While dtr.Read()
                    Dim Dato As New clInfoConversacionChat

                    Dato.ContadorConsumidor = dtr("ContadorConsumidor")
                    Dato.NombreConsumidor = dtr("NombreConsumidor")

                    Lista.Add(Dato)
                End While

            End If

            dtr.Close()



            Return Lista



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try



    End Function
#End Region


#Region "Control"
    Public Function LeerControl(Cuantos As Integer) As List(Of clDatosControl) Implements IwsAConsumer.LeerControl

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        Dim IdUsuarioAccede As Integer

        Try

            IdUsuarioAccede = ObtenerIdUsuario()
            bd = New BaseDatos



            sel = "SELECT TOP " & Cuantos & " * FROM Control ORDER BY Fecha DESC"

            Dim dtr As SqlDataReader

            Dim Lista As New List(Of clDatosControl)
            dtr = bd.ExecuteReader(sel)

            If dtr.HasRows Then
                While dtr.Read

                    Dim Dato As New clDatosControl

                    Dato.Descripcion = dtr("Descripcion")
                    Dato.DesdeDonde = dtr("DesdeDonde")
                    Dato.Dispositivo = dtr("Dispositivo")


                    If IsDBNull(dtr("Fecha")) Then
                        Dato.Fecha = Nothing
                    Else
                        Dato.Fecha = dtr("Fecha")
                    End If


                    Lista.Add(Dato)


                End While
            End If

            dtr.Close()
            bd.CerrarBD()

            ''TROZO ACCESOS
            'Dim DatosAcceso As New clDatosAcceso
            'DatosAcceso.Usuario = IdUsuarioAccede
            'DatosAcceso.Accion = "CONSULTA"
            'DatosAcceso.Tabla = "Familias"
            'DatosAcceso.Consulta = sel
            'DatosAcceso.Funcion = ObtenerNombreFuncion()
            'DatosAcceso.Descripcion = ""
            'DatosAcceso.IdRegistro = IdFamilia
            ''DatosAcceso.Fecha = now
            'EscribirDatosAcceso(DatosAcceso)
            ''FIN TROZO ACCESOS

            Return Lista



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function


    Public Function CambiarRutaALocalHost() As String Implements IwsAConsumer.CambiarRutaALocalHost
        'Return "http://localhost:5243/wsCM.svc/wsAConsumer.svc"
        Return ""
    End Function

    Public Function CambiarRutaAwsportalempleado() As String Implements IwsAConsumer.CambiarRutaAwsportalempleado
        'Return "http://wsAConsumer.tresbits.es/wsAConsumer.svc"
        Return ""
    End Function
    Public Function CambiarRutaA172_26_1_9() As String Implements IwsAConsumer.CambiarRutaA172_26_1_9
        'Return "http://172.26.1.9/wsAConsumer/wsAConsumer.svc"
        Return ""
    End Function
    Public Function CambiarRutaA213_229_136_118() As String Implements IwsAConsumer.CambiarRutaA213_229_136_118
        'Return "http://213.229.136.118/wsAConsumer/wsAConsumer.svc"
        Return ""
    End Function
#End Region

#Region "Registro"
    Public Function ObtenerTokenConsumidorDesdeAinia(ContadorConsumidor As Integer) As clDatosValidacion Implements IwsAConsumer.ObtenerTokenConsumidorDesdeAinia


        Dim clResul As New clResultado

        Dim DatosValidacion As New clDatosValidacion

        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        Dim IdUsuarioAccede As Integer
        Dim IdEmpresa As Integer

        Try

            Dim SoyAinia As Boolean = False

            Dim Origen As String = "WEB"

            IdEmpresa = ObtenerIdEmpresa()

            If IdEmpresa <> -4 Then
                IdUsuarioAccede = ObtenerIdUsuario()
                If IdUsuarioAccede <> ContadorConsumidor Then
                    clResul.Codigo = -1
                    clResul.Mensaje = "Usuario no autorizado -4"
                    Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
                    Throw fe
                End If
            End If

            bd = New BaseDatos


            Dim Id As Integer

            sel = "SELECT Contador FROM Consumidores U  WHERE Contador = " & ContadorConsumidor ' & " AND Baja = 0"
            Id = bd.Execute(sel, False, 0, False)

            If Id = 0 Then
                DatosValidacion.Id = -1
                DatosValidacion.Mensaje = "El usuario y contraseña indicado no se encuentran en la base de datos"
                Return DatosValidacion
            End If
            Dim Token As String
            Dim MinutosToken As Integer = 300
            Dim TablaUsuToken As String

            'If SoyAinia Then
            '    TablaUsuToken = "UsuTokenAinia"
            '    IdEmpresa = -4
            'Else
            '    TablaUsuToken = "UsuToken"
            'End If
            TablaUsuToken = "UsuToken"

            sel = "SELECT TOP 1 Token FROM " & TablaUsuToken & " WHERE IdUsu = " & Id & " AND FinToken >= '" & Microsoft.VisualBasic.Format(Now, "yyyyMMdd HH:mm:ss") & "'"
            Token = bd.Execute(sel, False, "", False)

            If Token = "" Then
                IdEmpresa = 0
                sel = "DELETE FROM " & TablaUsuToken & " WHERE IdUsu = " & Id
                bd.Execute(sel,,, False)
                Token = Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(Id.ToString & ":" & IdEmpresa.ToString & ":" & Microsoft.VisualBasic.Format(Now, "yyyyMMddHHmmssffff")))
                sel = "INSERT INTO " & TablaUsuToken & " (IdUsu, Token, FinToken,Origen) VALUES (" & Id & ",'" & Funciones.pf_ReplaceComillas(Token) & "', '" & Microsoft.VisualBasic.Format(DateAdd(DateInterval.Minute, MinutosToken, Now), "yyyyMMdd HH:mm:ss") & "','" & Origen & "')"
                bd.Execute(sel,,, False)
            Else
                sel = "UPDATE " & TablaUsuToken & " SET FinToken = '" & Microsoft.VisualBasic.Format(DateAdd(DateInterval.Minute, MinutosToken, Now), "yyyyMMdd HH:mm:ss") & "', Origen = '" & Origen & "' WHERE IdUsu = " & Id & " AND Token = '" & Token & "'"
                bd.Execute(sel,,, False)
            End If

            sel = "SELECT Nombre as NombreUsuario,'CONSUMIDOR' as GrupoPermisos,'' as NombreEmpresa FROM Consumidores WHERE Contador = " & Id

            Dim dtr As SqlDataReader

            dtr = bd.ExecuteReader(sel)

            If dtr.HasRows Then
                While dtr.Read

                    DatosValidacion.Id = Id
                    DatosValidacion.NombreUsuario = dtr("NombreUsuario")
                    DatosValidacion.Token = Token
                    DatosValidacion.GrupoPermisos = dtr("GrupoPermisos")
                    DatosValidacion.NombreEmpresa = dtr("NombreEmpresa")
                    DatosValidacion.Mensaje = ""

                End While
            End If

            dtr.Close()
            bd.CerrarBD()



            Return DatosValidacion



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function
    Public Function ObtenerToken(Usuario As String, Pass As String, Origen As String) As clDatosValidacion Implements IwsAConsumer.ObtenerToken


        Dim clResul As New clResultado

        Dim DatosValidacion As New clDatosValidacion

        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        Dim IdUsuarioAccede As Integer


        Try
            If IsNothing(Origen) Then
                Origen = ""
            End If
            Dim SoyAinia As Boolean = False
            '  IdUsuarioAccede = ObtenerIdUsuario()
            IdUsuarioAccede = 0
            bd = New BaseDatos


            Pass = Encriptacion.Encriptar(Pass, "LAMBDAPI")

            Dim Id As Integer

            sel = "SELECT Id FROM Usuarios U  WHERE UPPER(Usuario) = '" & Funciones.pf_ReplaceComillas(Usuario.ToUpper) & "' AND Pass = '" & Funciones.pf_ReplaceComillas(Pass) & "'" ' AND Baja = 0"
            Id = bd.Execute(sel, False, 0, False)

            If Id = 0 Then
                sel = "SELECT Contador FROM Consumidores U  WHERE UPPER(Email) = '" & Funciones.pf_ReplaceComillas(Usuario.ToUpper) & "' AND ClaveAPP = '" & Funciones.pf_ReplaceComillas(Pass) & "'" ' AND Baja = 0"
                Id = bd.Execute(sel, False, 0, False)

                If Id = 0 Then
                    DatosValidacion.Id = -1
                    DatosValidacion.Mensaje = "El usuario y contraseña indicado no se encuentran en la base de datos"
                    Return DatosValidacion
                End If
            Else
                SoyAinia = True
            End If


            Dim IdEmpresa As Integer = 0
            Dim Token As String
            Dim MinutosToken As Integer = 300
            Dim TablaUsuToken As String

            If SoyAinia Then
                TablaUsuToken = "UsuTokenAinia"
                IdEmpresa = -4
            Else
                TablaUsuToken = "UsuToken"
                IdEmpresa = 0
            End If

            sel = "SELECT TOP 1 Token FROM " & TablaUsuToken & " WHERE IdUsu = " & Id & " AND FinToken >= '" & Microsoft.VisualBasic.Format(Now, "yyyyMMdd HH:mm:ss") & "'"
            Token = bd.Execute(sel, False, "", False)

            If Token = "" Then
                sel = "DELETE FROM " & TablaUsuToken & " WHERE IdUsu = " & Id
                bd.Execute(sel,,, False)
                Token = Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(Id.ToString & ":" & IdEmpresa.ToString & ":" & Microsoft.VisualBasic.Format(Now, "yyyyMMddHHmmssffff")))
                sel = "INSERT INTO " & TablaUsuToken & " (IdUsu, Token, FinToken,Origen) VALUES (" & Id & ",'" & Funciones.pf_ReplaceComillas(Token) & "', '" & Microsoft.VisualBasic.Format(DateAdd(DateInterval.Minute, MinutosToken, Now), "yyyyMMdd HH:mm:ss") & "','" & Origen & "')"
                bd.Execute(sel,,, False)
            Else
                sel = "UPDATE " & TablaUsuToken & " SET FinToken = '" & Microsoft.VisualBasic.Format(DateAdd(DateInterval.Minute, MinutosToken, Now), "yyyyMMdd HH:mm:ss") & "', Origen = '" & Origen & "' WHERE IdUsu = " & Id & " AND Token = '" & Token & "'"
                bd.Execute(sel,,, False)
            End If

            If SoyAinia Then
                sel = "SELECT Nombre as NombreUsuario,'AINIA' as GrupoPermisos,'' as NombreEmpresa FROM Usuarios WHERE Id = " & Id
            Else
                sel = "SELECT Nombre as NombreUsuario,'CONSUMIDOR' as GrupoPermisos,'' as NombreEmpresa FROM Consumidores WHERE Contador = " & Id
                'Funciones.InsertarUltimoAcceso(Id)
            End If

            Dim dtr As SqlDataReader

            dtr = bd.ExecuteReader(sel)

            If dtr.HasRows Then
                While dtr.Read

                    DatosValidacion.Id = Id
                    DatosValidacion.NombreUsuario = dtr("NombreUsuario")
                    DatosValidacion.Token = Token
                    DatosValidacion.GrupoPermisos = dtr("GrupoPermisos")
                    DatosValidacion.NombreEmpresa = dtr("NombreEmpresa")
                    DatosValidacion.Mensaje = ""

                End While
            End If

            dtr.Close()
            bd.CerrarBD()



            Return DatosValidacion



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function
    Public Function ObtenerTokenTemporal(Id As Integer, IdTipo As Integer) As clResultado


        Dim clResul As New clResultado

        Dim DatosValidacion As New clDatosValidacion

        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        Dim IdUsuarioAccede As Integer


        Try

            '  IdUsuarioAccede = ObtenerIdUsuario()
            IdUsuarioAccede = 0
            bd = New BaseDatos



            Dim Token As String
            Token = Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(Id.ToString & ":" & IdTipo.ToString & ":" & Microsoft.VisualBasic.Format(Now, "yyyyMMddHHmmssffff")))

            Dim TablaUpdate As String = ""
            Dim CampoId As String = ""

            Select Case IdTipo
                Case -1
                    TablaUpdate = "ConsumidoresPteRegistro"
                    CampoId = "Id"
                Case -2
                    TablaUpdate = "CambiosContrasenaPte"
                    CampoId = "ContadorConsumidor"
                Case -3
                    TablaUpdate = "ConsumidoresPteRegistro"
                    CampoId = "Id"

                Case -9
                    sel = "INSERT INTO PrevioBaja (Id,TokenTemporal) VALUES (" & Id & ", '" & Token & "')"
                    bd.Execute(sel,,, False)

            End Select

            If IdTipo > -5 Then
                sel = "UPDATE " & TablaUpdate & " SET TokenTemporal ='" & Token & "' WHERE " & CampoId & " = " & Id
                bd.Execute(sel,,, False)
            End If


            bd.CerrarBD()

            clResul.Codigo = 0
            clResul.Mensaje = Token

            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function
#Region "VersionAPP"
    Public Function PubicarVersionAPP(ByVal DatosAPP As clDatosAPP) As clResultado Implements IwsAConsumer.PubicarVersionAPP


        Dim clResul As New clResultado
        Dim sel As String = String.Empty


        Dim bd As BaseDatos

        Try
            Configurar()
            bd = New BaseDatos

            If IsNothing(DatosAPP.Plataforma) Then
                DatosAPP.Plataforma = "ANDROID"
            End If

            Dim CampoActualizar As String

            If DatosAPP.Plataforma = "ANDROID" Then
                CampoActualizar = "VersionAndroid"
            Else
                CampoActualizar = "VersionIOS"
            End If

            sel = "UPDATE DatosAPP SET " & CampoActualizar & " = '" & DatosAPP.Version & "', ObligaSalir = " & pf_ReplaceTrueFalse(DatosAPP.ObligaSalir) & ", FechaPublicacion =GETDATE()"
            bd.Execute(sel,  , , False)

            If DatosAPP.Plataforma = "ANDROID" Then
                sel = "UPDATE DatosAPP SET Version = '" & DatosAPP.Version & "'"
                bd.Execute(sel,  , , False)
            End If


            bd.CerrarBD()

            clResul.Codigo = 0
            clResul.Mensaje = ""

            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel & " " & ex.Message)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try


    End Function

    Public Function ObtenerVersionAPP() As clDatosAPP Implements IwsAConsumer.ObtenerVersionAPP

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        '  Dim IdUsuarioAccede As Integer

        Try

            '  IdUsuarioAccede = ObtenerIdUsuario()


            bd = New BaseDatos
            Dim mensa As New clDatosAPP

            Dim dtr As SqlClient.SqlDataReader

            sel = "SELECT * FROM DatosAPP "
            dtr = bd.ExecuteReader(sel)

            If dtr.HasRows Then
                dtr.Read()

                mensa.Version = dtr("Version")
                mensa.ObligaSalir = dtr("ObligaSalir")

            End If

            dtr.Close()


            Return mensa



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function


    Public Function ObtenerVersionAPP2(Plataforma As String) As clDatosAPP Implements IwsAConsumer.ObtenerVersionAPP2

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        '  Dim IdUsuarioAccede As Integer

        Try

            '  IdUsuarioAccede = ObtenerIdUsuario()


            bd = New BaseDatos
            Dim mensa As New clDatosAPP

            Dim dtr As SqlClient.SqlDataReader

            sel = "SELECT * FROM DatosAPP "
            dtr = bd.ExecuteReader(sel)

            If dtr.HasRows Then
                dtr.Read()


                If Plataforma = "ANDROID" Then
                    mensa.Version = dtr("VersionAndroid")
                Else
                    mensa.Version = dtr("VersionIOS")
                End If

                mensa.ObligaSalir = dtr("ObligaSalir")

            End If

            dtr.Close()


            Return mensa



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function

#End Region

    Public Function CambiarContrasenaDentro(ByVal Pass As String) As clResultado Implements IwsAConsumer.CambiarContrasenaDentro


        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim IdUsuarioAccede As Integer

        IdUsuarioAccede = ObtenerIdUsuario()

        Dim bd As BaseDatos

        Try
            Configurar()
            bd = New BaseDatos

            Dim aff As Integer

            Dim PassEncriptada As String = Encriptacion.Encriptar(Pass, "LAMBDAPI")

            Dim PassAntes As String
            sel = "SELECT ClaveAPP FROM Consumidores WHERE Contador = " & IdUsuarioAccede
            PassAntes = bd.Execute(sel, False, "", False)

            sel = "INSERT INTO CambiosContrasena (ContadorConsumidor, ClaveAntes, Fecha) VALUES (" & IdUsuarioAccede & ", '" & Funciones.pf_ReplaceComillas(PassAntes) & "', GETDATE())"
            aff = bd.Execute(sel,,, False)

            sel = "UPDATE Consumidores SET ClaveAPP = '" & Funciones.pf_ReplaceComillas(PassEncriptada) & "' WHERE Contador = " & IdUsuarioAccede
            aff = bd.Execute(sel,,, False)

            If aff > 0 Then
                clResul.Codigo = 0
                clResul.Mensaje = "Contraseña modificada correctamente"
            Else
                clResul.Codigo = -1
                clResul.Mensaje = "Error al cambiar la contraseña. Inténtelo más tarde"
            End If

            bd.CerrarBD()
            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel & " " & ex.Message)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try





    End Function
    Public Function CambiarContrasenaFuera_1(ByVal Usu As String) As clResultado Implements IwsAConsumer.CambiarContrasenaFuera_1


        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim IdUsuarioAccede As Integer
        Dim TokenTemporal As String

        Dim bd As BaseDatos

        Try
            Configurar()
            bd = New BaseDatos

            Dim aff As Integer

            sel = "SELECT Contador FROM Consumidores WHERE Email = '" & Funciones.pf_ReplaceComillas(Usu) & "'" ' AND Baja = 0"
            IdUsuarioAccede = bd.Execute(sel, False, 0, False)

            If IdUsuarioAccede = 0 Then
                clResul.Codigo = -1
                clResul.Mensaje = "El email " & Usu & " no se encuentra en la base de datos "
                bd.CerrarBD()
                Return clResul
            End If


            'Dim PassAntes As String
            'sel = "SELECT ClaveAPP FROM Consumidores WHERE Contador = " & IdUsuarioAccede
            'PassAntes = bd.Execute(sel, False, "", False)

            'sel = "INSERT INTO CambiosContrasena (ContadorConsumidor, ClaveAntes, Fecha) VALUES (" & IdUsuarioAccede & ", '" & Funciones.pf_ReplaceComillas(PassAntes) & "', GETDATE())"
            'aff = bd.Execute(sel,,, False)

            clResul = ObtenerTokenTemporal(IdUsuarioAccede, -2)
            TokenTemporal = clResul.Mensaje

            sel = "DELETE FROM CambiosContrasenaPte WHERE ContadorConsumidor = " & IdUsuarioAccede
            bd.Execute(sel,,, False)

            sel = "INSERT INTO CambiosContrasenaPte (ContadorConsumidor, Email, Pass, Fecha, TokenTemporal, Codigo) VALUES (" & IdUsuarioAccede & ", '" & Funciones.pf_ReplaceComillas(Usu) & "','', GETDATE(),'" & TokenTemporal & "','')"
            aff = bd.Execute(sel,,, False)

            clResul.Codigo = 0
            clResul.Mensaje = TokenTemporal

            bd.CerrarBD()
            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel & " " & ex.Message)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try





    End Function
    Public Function CambiarContrasenaFuera_2(ByVal Pass As String) As clResultado Implements IwsAConsumer.CambiarContrasenaFuera_2


        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim IdUsuarioAccede As Integer

        IdUsuarioAccede = ObtenerIdUsuario()


        If Pass.Contains("%") Or Pass.Contains("?") Or Pass.Contains("|") Or Pass.Contains("&") Or Pass.Contains("-") Or Pass.Contains("/") Then
            clResul.Codigo = -3
            clResul.Mensaje = "La contraseña no puede contener los símbolos %,?,|,&,-,/"
            Return clResul
        End If


        Dim bd As BaseDatos

        Try
            Configurar()
            bd = New BaseDatos

            Dim aff As Integer

            Dim Codigo As String = ObtenerNumeroAleatorio(4)


            Pass = Encriptacion.Encriptar(Pass, "LAMBDAPI")
            sel = "UPDATE CambiosContrasenaPte SET Pass = '" & Funciones.pf_ReplaceComillas(Pass) & "', Codigo  = '" & Funciones.pf_ReplaceComillas(Codigo) & "' WHERE ContadorConsumidor = " & IdUsuarioAccede
            aff = bd.Execute(sel, ,, False)


            Dim Asunto As String = "Cambio contraseña ainia Consumer"
            Dim Texto As String = ""
            Dim TextoSiNoEs As String
            Dim Email As String

            sel = "SELECT Email FROM CambiosContrasenaPte WHERE ContadorConsumidor = " & IdUsuarioAccede
            Email = bd.Execute(sel, False,, False)

            Texto = ""
            'Enviar EMAIL

            'Texto = vbCrLf & "Bienvenido/a a ainia Consumer Mobile, ya eres uno de los nuestros!!!" & vbCrLf & vbCrLf & "Te recordamos tus datos de acceso:" & vbCrLf & vbCrLf & "Usuario: " & InfoConsumidor.Email & vbCrLf & "Contraseña: " & Encriptacion.DesEncriptar(InfoConsumidor.ClaveAPP, "LAMBDAPI")
            Texto = vbCrLf & "Te escribimos este email porque has solicitido un cambio de contraseña para acceder a los servicios de ainia consumer." & vbCrLf & vbCrLf & "Para completar el proceso, deberás introducir el siguiente código:" & vbCrLf & Codigo

            TextoSiNoEs = vbCrLf & "Atentamente, " & vbCrLf & vbCrLf & "El equipo de ainia Consumer" & vbCrLf & "consumidores@ainia.es"
            Texto = Texto & vbCrLf & vbCrLf & TextoSiNoEs

            If EnviarCorreoConCuentaConfiguradaConImagen("", Email, , Asunto, Texto) Then

            Else
                Texto = "Error enviar código cambio contraseña al email " & vbCrLf & "Mensaje desde la web"

                EnviarCorreoConCuentaConfigurada("", GL_EmailIncidencias, "", "Error en la web", Texto, "")
            End If


            clResul.Codigo = 0
            clResul.Mensaje = ""

            bd.CerrarBD()
            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel & " " & ex.Message)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try





    End Function
    Public Function CambiarContrasenaFuera_3(ByVal Codigo As String) As clResultado Implements IwsAConsumer.CambiarContrasenaFuera_3


        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim IdUsuarioAccede As Integer

        IdUsuarioAccede = ObtenerIdUsuario()


        Dim bd As BaseDatos

        Try
            Configurar()
            bd = New BaseDatos


            sel = "SELECT Codigo FROM CambiosContrasenaPte WHERE ContadorConsumidor = " & IdUsuarioAccede
            Dim CodigoAlmacenado As String = bd.Execute(sel, False,, False)

            If Codigo = CodigoAlmacenado Then

                Dim PassAntes As String
                sel = "SELECT ClaveAPP FROM Consumidores WHERE Contador = " & IdUsuarioAccede
                PassAntes = bd.Execute(sel, False, "", False)

                sel = "INSERT INTO CambiosContrasena (ContadorConsumidor, ClaveAntes, Fecha) VALUES (" & IdUsuarioAccede & ", '" & Funciones.pf_ReplaceComillas(PassAntes) & "', GETDATE())"
                bd.Execute(sel,,, False)

                sel = "SELECT Pass FROM CambiosContrasenaPte WHERE ContadorConsumidor = " & IdUsuarioAccede
                Dim PassEncriptada As String = bd.Execute(sel, False,, False)

                sel = "UPDATE Consumidores SET ClaveAPP = '" & Funciones.pf_ReplaceComillas(PassEncriptada) & "' WHERE Contador = " & IdUsuarioAccede
                bd.Execute(sel,,, False)

                clResul.Codigo = 0
                clResul.Mensaje = ""
            Else
                clResul.Codigo = -1
                clResul.Mensaje = "El código no es correcto"
            End If


            bd.CerrarBD()
            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel & " " & ex.Message)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try





    End Function
    Public Function ValidarEmail(Codigo As String) As clResultado Implements IwsAConsumer.ValidarEmail


        Dim clResul As New clResultado

        Dim bd As BaseDatos
        Dim sel As String = String.Empty


        Try

            Dim CodigoDesEncriptado As String
            Dim EmailDesEncriptado As String
            Dim FechaDesEncriptado As String

            Try
                CodigoDesEncriptado = Encriptacion.DesEncriptar(Codigo, "LAMBDAPI")
                EmailDesEncriptado = Split(CodigoDesEncriptado, "|")(0)
                FechaDesEncriptado = Split(CodigoDesEncriptado, "|")(1)
            Catch ex As Exception
                clResul.Codigo = -1
                clResul.Mensaje = "Enlace no válido"
                Return clResul
            End Try

            bd = New BaseDatos

            Dim Id As Integer
            sel = "SELECT Id FROM ConsumidoresPteRegistro WHERE GETDATE() < '" & FechaDesEncriptado & "' AND Email = '" & pf_ReplaceComillas(EmailDesEncriptado) & "' AND PendienteCompletarRegistro= 1 "
            Id = bd.Execute(sel, False, 0, False)

            Dim Pass As String
            sel = "SELECT Pass FROM ConsumidoresPteRegistro WHERE GETDATE() < '" & FechaDesEncriptado & "' AND Email = '" & pf_ReplaceComillas(EmailDesEncriptado) & "' AND PendienteCompletarRegistro= 1 "
            Pass = bd.Execute(sel, False, 0, False)

            If Id = 0 Then
                clResul.Codigo = -2
                clResul.Mensaje = "Enlace no válido o caducado"
                bd.CerrarBD()
                Return clResul
            End If


            bd.CerrarBD()

            clResul = ObtenerTokenTemporal(Id, -1)
            clResul.InformacionAdicional = Pass

            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try


    End Function
    Public Function PonerEmailPendiente(Codigo As String) As clResultado Implements IwsAConsumer.PonerEmailPendiente


        Dim clResul As New clResultado

        Dim bd As BaseDatos
        Dim sel As String = String.Empty


        Try

            Dim CodigoDesEncriptado As String


            Try
                CodigoDesEncriptado = Encriptacion.DesEncriptar(Codigo, "LAMBDAPI")

            Catch ex As Exception
                clResul.Codigo = -1
                clResul.Mensaje = "Enlace no válido"
                Return clResul
            End Try

            bd = New BaseDatos

            Dim aff As Integer

            sel = "UPDATE ConsumidoresPteRegistro SET PendienteValidarEmail = 1  WHERE UPPER(Email) = '" & pf_ReplaceComillas(CodigoDesEncriptado) & "' AND PendienteValidarEmail= 1 "
            aff = bd.Execute(sel)

            sel = "SELECT MAX(Id) FROM ConsumidoresPteRegistro  WHERE UPPER(Email) = '" & pf_ReplaceComillas(CodigoDesEncriptado) & "'"
            Dim MaxId As Integer
            MaxId = bd.Execute(sel, False,, False)

            sel = "DELETE FROM ConsumidoresPteRegistro  WHERE UPPER(Email) = '" & pf_ReplaceComillas(CodigoDesEncriptado) & "' AND Id <> " & MaxId
            bd.Execute(sel, )

            clResul.Codigo = 0
            clResul.Mensaje = ""


            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try


    End Function
    Public Function AltaPendienteRegistro(ByVal InfoConsumidor As clInfoPteRegistro) As clResultado Implements IwsAConsumer.AltaPendienteRegistro


        Dim clResul As New clResultado
        Dim sel As String = String.Empty

        Dim bd As BaseDatos

        Try
            Configurar()
            bd = New BaseDatos
            If Not validar_Mail(InfoConsumidor.Email) Then
                clResul.Codigo = -1
                clResul.Mensaje = "El email no es válido"
                Return clResul
            End If
            sel = "SELECT COUNT(*) FROM Consumidores WHERE UPPER(EMAIL) = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.Email.ToUpper.Trim) & "'"
            Dim Cuantos As Integer
            Cuantos = bd.Execute(sel, False,, False)

            If Cuantos > 0 Then
                clResul.Codigo = -1
                clResul.Mensaje = "Este usuario ya está dado de alta en la base de datos. Si no recuerda su contraseña, vaya a Recordar Contraseña"

                bd.CerrarBD()
            Else

                sel = "INSERT INTO ConsumidoresPteRegistroPerdidos (" &
                    " Email,Pass,Fecha,PendienteCompletarRegistro, FechaAltaDefinitiva, TokenTemporal,APP_WEB,Codigo)  " &
                    " SELECT Email,Pass,Fecha,PendienteCompletarRegistro, FechaAltaDefinitiva, TokenTemporal,APP_WEB ,Codigo FROM ConsumidoresPteRegistro WHERE UPPER(Email) = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.Email.ToUpper.Trim) & "'"
                bd.Execute(sel,  , , False)

                sel = "DELETE FROM ConsumidoresPteRegistro WHERE UPPER(Email) = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.Email.ToUpper.Trim) & "'"
                bd.Execute(sel,  , , False)

                sel = "INSERT INTO ConsumidoresPteRegistro (" &
           " Email,Pass,Fecha,PendienteCompletarRegistro, FechaAltaDefinitiva, TokenTemporal,APP_WEB,Codigo) VALUES " &
           "('" & Funciones.pf_ReplaceComillas(InfoConsumidor.Email.ToUpper.Trim) & "'" &
           ",'" & Funciones.pf_ReplaceComillas(Encriptacion.Encriptar(InfoConsumidor.Pass.Trim, "LAMBDAPI")) & "'" &
           ", GETDATE(),1 ,NULL ,'','WEB','' " &
           ")"
                bd.Execute(sel,  , , False)

                Dim FechaAlta As Date
                sel = "SELECT DATEADD (HOUR,48 ,Fecha) FROM ConsumidoresPteRegistro WHERE UPPER(Email) = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.Email.ToUpper.Trim) & "'"
                FechaAlta = bd.Execute(sel, False)

                bd.CerrarBD()


                Dim CodigoAcceso As String = Encriptacion.Encriptar(InfoConsumidor.Email & "|" & Microsoft.VisualBasic.Format(FechaAlta, "yyyyMMdd HH:mm"), "LAMBDAPI")

                'If Resultado > 0 Then
                '    clResul.Mensaje = "ALTA CORRECTA"
                'Else
                '    clResul.Mensaje = "Error al dar de alta el consumidor"
                'End If
                Dim Asunto As String = "Confirmación de registro en ainia Consumer"
                Dim Texto As String = ""
                Dim TextoSiNoEs As String


                Dim DireccionWeb As String



                DireccionWeb = "http://portalconsumidor.ainia.es/auth/validaremail/"

                Texto = vbCrLf & "Muchas gracias por registrarte en ainia Consumer." & vbCrLf & vbCrLf & "Para finalizar tu registro tan sólo tienes que hacer clic en el siguiente enlace y completar tu ficha:" & vbCrLf & vbCrLf & DireccionWeb & CodigoAcceso &
                    vbCrLf & "Este enlace será válido durante las próximas 48 horas." &
                    vbCrLf & vbCrLf & "Si no puedes acceder a la página, copia la dirección (URL) y pégala en una ventana nueva del navegador." & vbCrLf & vbCrLf & "Si has recibido este mensaje de correo electrónico y no has solicitado registrarte en ainia Consumer, es probable que otro usuario haya introducido tu dirección de  correo electrónico por error al intentar llevar a cabo este proceso. En ese caso, no es necesario que hagas nada. Simplemente,  ignora este mensaje de correo electrónico y el registro no se confirmará."


                TextoSiNoEs = vbCrLf & vbCrLf & "Atentamente, " & vbCrLf & vbCrLf & "El equipo de ainia Consumer" & vbCrLf & "consumidores@ainia.es"
                Texto = Texto & vbCrLf & vbCrLf & TextoSiNoEs

                If EnviarCorreoConCuentaConfiguradaConImagen("", InfoConsumidor.Email, , Asunto, Texto) Then
                    clResul.Codigo = 0
                    clResul.Mensaje = "Le hemos enviado un email con las intrucciones para finalizar el proceso de alta."
                Else

                    clResul.Codigo = -2
                    clResul.Mensaje = "No se pudo enviar el email de confirmación a la dirección " & InfoConsumidor.Email.Trim & vbCrLf & "Si la dirección es correcta, inténtelo de nuevo más tarde."

                    Texto = "Error enviar email bienvenida " & InfoConsumidor.Email & vbCrLf & "Mensaje desde la web"

                    EnviarCorreoConCuentaConfigurada("", GL_EmailIncidencias, "", "Error en la web", Texto, "")
                End If


            End If






            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel & " " & ex.Message)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try





    End Function
    Public Function AltaPendienteRegistroAPP(ByVal InfoConsumidor As clInfoConsumidor) As clResultado Implements IwsAConsumer.AltaPendienteRegistroAPP

        Dim LLego As String = ""
        Dim clResul As New clResultado
        Dim sel As String = String.Empty

        Dim bd As BaseDatos

        Try

            If Not validar_Mail(InfoConsumidor.Email) Then
                clResul.Codigo = -1
                clResul.Mensaje = "El email no es válido"
                Return clResul
            End If

            Configurar()
            bd = New BaseDatos

            sel = "SELECT COUNT(*) FROM Consumidores WHERE UPPER(EMAIL) = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.Email.ToUpper.Trim) & "'"
            Dim Cuantos As Integer
            Cuantos = bd.Execute(sel, False,, False)

            If Cuantos > 0 Then
                clResul.Codigo = -1
                clResul.Mensaje = "Este usuario ya está dado de alta en la base de datos. Si no recuerda su contraseña, vaya a Recordar Contraseña"

                bd.CerrarBD()
            Else

                If IsNothing(InfoConsumidor.IBAN) Then
                    InfoConsumidor.IBAN = ""
                Else
                    InfoConsumidor.IBAN = InfoConsumidor.IBAN.Trim
                End If

                If IsNothing(InfoConsumidor.NIF) Then
                    InfoConsumidor.NIF = ""
                Else
                    InfoConsumidor.NIF = InfoConsumidor.NIF.Trim
                End If


                If Not IsNothing(InfoConsumidor.NIF) AndAlso InfoConsumidor.NIF <> "" Then
                    Try
                        If Not NumeroNIF.CompruebaNif(InfoConsumidor.NIF).EsCorrecto Then
                            clResul.Codigo = -1
                            clResul.Mensaje = "El DNI no es correcto"
                            bd.CerrarBD()
                            Return clResul
                        End If
                    Catch ex As Exception

                        clResul.Codigo = -1
                        If InfoConsumidor.NIF.Length < 9 Then
                            clResul.Mensaje = "El DNI no es correcto"
                        Else
                            clResul.Mensaje = "El DNI no es correcto. Asegúrsese de que no falta ningún dígito"
                        End If

                        bd.CerrarBD()
                        Return clResul
                    End Try

                End If


                If Not IsNothing(InfoConsumidor.NIF) AndAlso InfoConsumidor.NIF <> "" Then
                    sel = "SELECT COUNT(*) FROM Consumidores WHERE NIF = '" & pf_ReplaceComillas(InfoConsumidor.NIF) & "'"
                    Dim CuantosEmails As String = bd.Execute(sel, False, "", False)

                    If CuantosEmails > 0 Then
                        clResul.Codigo = -1
                        clResul.Mensaje = "Ya existe un consumidor con el DNI/NIE indicado"
                        bd.CerrarBD()
                        Return clResul
                    End If
                End If

                If Not IsNothing(InfoConsumidor.IBAN) AndAlso InfoConsumidor.IBAN <> "" Then
                    If Not Funciones.ValidarCuentaBancaria(InfoConsumidor.IBAN) Then
                        clResul.Codigo = -1
                        clResul.Mensaje = "El IBAN no es correcto"
                        Return clResul
                    End If
                End If



                sel = "INSERT INTO ConsumidoresPteRegistroPerdidos (" &
                    " Email,Pass,Fecha,PendienteCompletarRegistro, FechaAltaDefinitiva, TokenTemporal,APP_WEB,Codigo)  " &
                    " SELECT Email,Pass,Fecha,PendienteCompletarRegistro, FechaAltaDefinitiva, TokenTemporal,APP_WEB,Codigo FROM ConsumidoresPteRegistro WHERE UPPER(Email) = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.Email.ToUpper.Trim) & "'"
                bd.Execute(sel,  , , False)

                sel = "DELETE FROM ConsumidoresPteRegistro WHERE UPPER(Email) = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.Email.ToUpper.Trim) & "'"
                bd.Execute(sel,  , , False)

                sel = "DELETE FROM ConsumidoresPendienteRegistroAPP WHERE UPPER(Email) = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.Email.ToUpper.Trim) & "'"
                bd.Execute(sel,  , , False)

                Dim Codigo As String = ObtenerNumeroAleatorio(4)

                sel = "INSERT INTO ConsumidoresPteRegistro (" &
                       " Email,Pass,Fecha,PendienteCompletarRegistro, FechaAltaDefinitiva, TokenTemporal,APP_WEB,Codigo) VALUES " &
                       "('" & Funciones.pf_ReplaceComillas(InfoConsumidor.Email.ToUpper.Trim) & "'" &
                       ",'" & Funciones.pf_ReplaceComillas(Encriptacion.Encriptar(InfoConsumidor.ClaveAPP.Trim, "LAMBDAPI")) & "'" &
                       ", GETDATE(),1 ,NULL ,'','APP', '" & Codigo & "' " &
                       ")"
                bd.Execute(sel,  , , False)




                InfoConsumidor.Ciudad = InfoConsumidor.Provincia
                Dim strFechaNacimiento As String
                strFechaNacimiento = InfoConsumidor.DiaDeNacimiento.ToString & "/" & InfoConsumidor.MesDeNacimiento.ToString & "/" & InfoConsumidor.AnoDeNacimiento.ToString
                InfoConsumidor.FechaDeNacimiento = CDate(strFechaNacimiento)
                If IsNothing(InfoConsumidor.TipoAlta) OrElse InfoConsumidor.TipoAlta = "" Then
                    InfoConsumidor.TipoAlta = "APP"
                End If

                If IsNothing(InfoConsumidor.Apellido1) Then
                    InfoConsumidor.Apellido1 = ""
                End If

                If IsNothing(InfoConsumidor.Apellido2) Then
                    InfoConsumidor.Apellido2 = ""
                End If
                LLego = "llego 1"
                Dim Id As Integer
                sel = "SELECT MAX(Id) FROM ConsumidoresPteRegistro WHERE UPPER(Email) = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.Email.ToUpper.Trim) & "'"
                LLego = "llego 2"
                Id = bd.Execute(sel, False,, False)
                LLego = "llego 3. Id = " & Id

                sel = "INSERT INTO ConsumidoresPendienteRegistroAPP (" &
           " [Contador],FechaDeInscripcion, [Ciudad], [Nombre], Apellido1, Apellido2, [NIF], [Sexo], [FechaDeNacimiento], [Nacionalidad] " &
           " ,[Provincia],[CodigoPostal]" &
           "  ,[TelefonoMovil] " &
           " ,[Email] " &
           " ,[TipoAlta],[CuentaBancaria] " &
           " ,ClaveAPP ,AceptaPoliticaPrivacidad,AceptaUsuDatosEncuestas)" &
           " VALUES (" &
           Id &
           ", GETDATE() " &
           ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.Ciudad.ToUpper.Trim) & "'" &
           ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.Nombre.ToUpper.Trim) & "'" &
           ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.Apellido1.ToUpper.Trim) & "'" &
           ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.Apellido2.ToUpper.Trim) & "'" &
           ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.NIF.ToUpper.Trim) & "'" &
           ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.Sexo.ToUpper.Trim) & "'" &
           ",'" & Microsoft.VisualBasic.Format(InfoConsumidor.FechaDeNacimiento, "yyyyMMdd") & "'" &
           ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.Nacionalidad.Trim) & "'" &
            ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.Ciudad.ToUpper.Trim) & "'" &
            ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.CodPostal.ToUpper.Trim) & "'" &
             ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.TelefonoMovil.ToUpper.Trim) & "'" &
             ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.Email.Trim) & "'" &
             ",'" & InfoConsumidor.TipoAlta & "'" &
             ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.IBAN.ToUpper.Trim) & "'" &
             ",'" & Funciones.pf_ReplaceComillas(Encriptacion.Encriptar(InfoConsumidor.ClaveAPP.Trim, "LAMBDAPI")) & "'" &
              ",GETDATE(),GETDATE())"
                bd.Execute(sel,  , , False)

                Dim Asunto As String = "Confirmación de registro en ainia Consumer"
                Dim Texto As String = ""
                Dim TextoSiNoEs As String


                LLego = "llego 4. Sel = " & sel
                Texto = vbCrLf & "Muchas gracias por registrarte en ainia Consumer." & vbCrLf & vbCrLf & "Para finalizar tu registro tan sólo tienes que introducir estos dígitos en la app:" & vbCrLf & vbCrLf & Codigo


                TextoSiNoEs = vbCrLf & vbCrLf & "Atentamente, " & vbCrLf & vbCrLf & "El equipo de ainia Consumer" & vbCrLf & "consumidores@ainia.es"
                Texto = Texto & vbCrLf & vbCrLf & TextoSiNoEs

                If EnviarCorreoConCuentaConfiguradaConImagen("", InfoConsumidor.Email, , Asunto, Texto) Then
                    clResul.Codigo = 0
                    clResul.Mensaje = "Le hemos enviado un email con las intrucciones para finalizar el proceso de alta."
                    clResul.InformacionAdicional = ObtenerTokenTemporal(Id, -3).Mensaje
                Else

                    clResul.Codigo = -2
                    clResul.Mensaje = "No se pudo enviar el email de confirmación a la dirección " & InfoConsumidor.Email.Trim & vbCrLf & "Si la dirección es correcta, inténtelo de nuevo más tarde."

                    Texto = "Error enviar email bienvenida " & InfoConsumidor.Email & vbCrLf & "Mensaje desde la web"

                    EnviarCorreoConCuentaConfigurada("", GL_EmailIncidencias, "", "Error en la web", Texto, "")
                End If
                LLego = "llego 5."

            End If






            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel & " " & ex.Message)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message & vbCrLf & "Llego: " & LLego

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try





    End Function
    Public Function ValidarCodigoAltaAPP(ByVal Email As String, ByVal Codigo As String) As clResultado Implements IwsAConsumer.ValidarCodigoAltaAPP


        Dim clResul As New clResultado
        Dim sel As String = String.Empty

        Dim bd As BaseDatos

        Try
            Configurar()
            bd = New BaseDatos



            Dim Where As String = " WHERE UPPER(EMAIL) = '" & Funciones.pf_ReplaceComillas(Email.ToUpper.Trim) & "' AND APP_WEB = 'APP' AND PendienteCompletarRegistro =1"
            EscribirEnControl("ValidarCodigoAltaAPP1")
            sel = "SELECT COUNT(*) FROM ConsumidoresPteRegistro " & Where
            Dim Cuantos As Integer
            Cuantos = bd.Execute(sel, False,, False)

            If Cuantos > 0 Then
                sel = "SELECT Codigo FROM ConsumidoresPteRegistro " & Where
                Dim CodigoEnBd As String = bd.Execute(sel, False, "", False)
                If Codigo.Trim = CodigoEnBd Then
                    clResul.Codigo = 0
                    clResul.Mensaje = "Código correcto"
                Else
                    clResul.Codigo = -1
                    clResul.Mensaje = "El código introducido es incorrecto"
                    bd.CerrarBD()
                    Return clResul
                End If

                sel = "SELECT Id FROM ConsumidoresPteRegistro " & Where
                Dim Id As Integer = bd.Execute(sel, False, 0, False)



                Dim InfoConsumidor As New clInfoConsumidor

                sel = "SELECT * FROM ConsumidoresPendienteRegistroAPP WHERE Contador = " & Id
                bd.LlenarDataSet(sel, "T")
                Dim dt As DataTable = bd.ds.Tables(0)

                If dt.Rows.Count = 0 Then
                    clResul.Codigo = -3
                    clResul.Mensaje = "Hubo un error en el proceso de alta. Por favor, vuelva a registrarse."
                    bd.CerrarBD()
                    Return clResul
                End If

                InfoConsumidor.AceptaPoliticaPrivacidad = True
                InfoConsumidor.AceptaUsuDatosEncuestas = True
                InfoConsumidor.Alergias2 = New List(Of clAlergias)
                InfoConsumidor.AnimalesDomesticos = New List(Of String)
                InfoConsumidor.AnoDeNacimiento = Year(dt.Rows(0)("FechaDeNacimiento"))
                InfoConsumidor.Ciudad = dt.Rows(0)("Ciudad")
                InfoConsumidor.ClaveAPP = dt.Rows(0)("ClaveAPP")
                InfoConsumidor.CodPostal = dt.Rows(0)("CodigoPostal")
                InfoConsumidor.ComoNosHasConocido = ""
                InfoConsumidor.ComprasPorInternet = False
                InfoConsumidor.Contador = 0
                InfoConsumidor.ContadorPadre = 0
                InfoConsumidor.DiaDeNacimiento = Day(dt.Rows(0)("FechaDeNacimiento"))
                InfoConsumidor.Direccion = ""
                InfoConsumidor.Disponiblidad = New List(Of String)
                InfoConsumidor.Email = dt.Rows(0)("Email")
                InfoConsumidor.Especialidad = ""
                InfoConsumidor.EstablecimientosDeCompra = New List(Of String)
                InfoConsumidor.EstadoCivil = ""
                InfoConsumidor.FechaDeNacimiento = dt.Rows(0)("FechaDeNacimiento")
                InfoConsumidor.Hijo = False
                InfoConsumidor.HorariosDisponibles = New List(Of clHorariosDisponibles)
                InfoConsumidor.IBAN = dt.Rows(0)("CuentaBancaria")
                InfoConsumidor.InfoHijos = New List(Of clInfoHijo)
                InfoConsumidor.IngresosFamiliares = 0
                InfoConsumidor.MesDeNacimiento = Month(dt.Rows(0)("FechaDeNacimiento"))
                InfoConsumidor.MotivoNoAPP = ""
                InfoConsumidor.Nacionalidad = dt.Rows(0)("Nacionalidad")
                InfoConsumidor.NIF = dt.Rows(0)("NIF")
                InfoConsumidor.NivelEstudios = ""
                InfoConsumidor.Nombre = dt.Rows(0)("Nombre")
                InfoConsumidor.Apellido1 = dt.Rows(0)("Apellido1")
                InfoConsumidor.Apellido2 = dt.Rows(0)("Apellido2")
                InfoConsumidor.OtroPanelConsumidores = False
                InfoConsumidor.PersonasConviven = New List(Of clPersonasConviven)
                InfoConsumidor.PersonasEnElHogar = 0
                InfoConsumidor.PersonasTrabajan = 0
                InfoConsumidor.Poblacion = ""
                InfoConsumidor.PoliticaPrivacidadAceptada = True
                InfoConsumidor.ProductosPorcentajes = New List(Of clProductosPorcentajes)
                InfoConsumidor.Profesion = ""
                InfoConsumidor.ProfesionConyuge = ""
                InfoConsumidor.Provincia = dt.Rows(0)("Provincia")
                InfoConsumidor.ResponsableDeLaCompra = ""
                InfoConsumidor.SectorEmpresa = ""
                InfoConsumidor.Sexo = dt.Rows(0)("Sexo")
                InfoConsumidor.SoloEstudiosOnLine = False
                InfoConsumidor.TelefonoFijo = ""
                InfoConsumidor.TelefonoMovil = dt.Rows(0)("TelefonoMovil")
                InfoConsumidor.TipoAlta = dt.Rows(0)("TipoAlta")


                If Not IsNothing(InfoConsumidor.NIF) AndAlso InfoConsumidor.NIF <> "" Then
                    sel = "SELECT COUNT(*) FROM Consumidores WHERE NIF = '" & pf_ReplaceComillas(InfoConsumidor.NIF) & "'"
                    Dim CuantosEmails As String = bd.Execute(sel, False, "", False)

                    If CuantosEmails > 0 Then
                        clResul.Codigo = -1
                        clResul.Mensaje = "Ya existe un consumidor con el DNI/NIE indicado"
                        bd.CerrarBD()
                        Return clResul
                    End If
                End If


                If Not IsNothing(InfoConsumidor.NIF) AndAlso InfoConsumidor.NIF <> "" Then

                    Try
                        If Not NumeroNIF.CompruebaNif(InfoConsumidor.NIF).EsCorrecto Then
                            clResul.Codigo = -1
                            clResul.Mensaje = "El DNI no es correcto"
                            bd.CerrarBD()
                            Return clResul
                        End If
                    Catch ex As Exception

                        clResul.Codigo = -1
                        If InfoConsumidor.NIF.Length < 9 Then
                            clResul.Mensaje = "El DNI no es correcto"
                        Else
                            clResul.Mensaje = "El DNI no es correcto. Asegúrsese de que no falta ningún dígito"
                        End If

                        bd.CerrarBD()
                        Return clResul
                    End Try
                End If

                If IsNothing(InfoConsumidor.IBAN) Then
                    InfoConsumidor.IBAN = ""
                Else
                    InfoConsumidor.IBAN = InfoConsumidor.IBAN.Trim
                End If


                If Not IsNothing(InfoConsumidor.IBAN) AndAlso InfoConsumidor.IBAN <> "" Then
                    If Not Funciones.ValidarCuentaBancaria(InfoConsumidor.IBAN) Then
                        clResul.Codigo = -1
                        clResul.Mensaje = "El IBAN no es correcto"
                        bd.CerrarBD()
                        Return clResul
                    End If
                End If


                clResul = InsertarConsumidor(InfoConsumidor, True)

                If clResul.Codigo > 0 Then
                    clResul.Codigo = 0
                    sel = "UPDATE ConsumidoresPteRegistro SET PendienteCompletarRegistro = 0 WHERE Id = " & Id
                    bd.Execute(sel,,, False)
                End If
            Else

                clResul.Codigo = -2
                clResul.Mensaje = "No se encuentra el usuario"


            End If


            bd.CerrarBD()


            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel & " " & ex.Message)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try





    End Function
#End Region

#Region "Consumidor"
    Public Function ObtenerInfoConsumidor() As clInfoConsumidor Implements IwsAConsumer.ObtenerInfoConsumidor

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        Dim IdUsuarioAccede As Integer

        Try

            IdUsuarioAccede = ObtenerIdUsuario()
            bd = New BaseDatos

            Dim Dato = New clInfoConsumidor

            sel = "SELECT TOP 1 Contador,Nombre,Apellido1,Apellido2,NIF,Direccion,Provincia,Poblacion,CodigoPostal,TelefonoFijo ,TelefonoMovil ,Email ,EstadoCivil, Sexo,FechaDeNacimiento,Nacionalidad,NivelEstudios " &
                ",Profesion,ComprasPorInternet,ResponsableDeLaCompra,OtroPanelDeConsumidores,PersonasEnElHogar,ComoNosHasConocido,IngresosFamiliares,PersonasTrabajan, CuentaBancaria " &
                ", SoloEstudiosOnLine,AceptaPoliticaPrivacidad, OnLine, Domicilio, Presencial FROM Consumidores WHERE Contador = " & IdUsuarioAccede

            Dim dtr As SqlDataReader


            dtr = bd.ExecuteReader(sel)

            If dtr.HasRows Then
                dtr.Read()

                Dato = New clInfoConsumidor

                Dato.Contador = dtr("Contador")
                Dato.Nombre = dtr("Nombre")
                Dato.Apellido1 = dtr("Apellido1")
                Dato.Apellido2 = dtr("Apellido2")
                Dato.NIF = dtr("NIF")
                Dato.Direccion = dtr("Direccion")
                Dato.Provincia = dtr("Provincia")
                Dato.Poblacion = dtr("Poblacion")
                Dato.CodPostal = dtr("CodigoPostal")
                Dato.TelefonoFijo = dtr("TelefonoFijo")
                Dato.TelefonoMovil = dtr("TelefonoMovil")
                Dato.Email = dtr("Email")
                Dato.EstadoCivil = dtr("EstadoCivil")
                Dato.Sexo = dtr("Sexo")
                '  Dato.FechaDeNacimiento = dtr("FechaDeNacimiento")
                Dato.Nacionalidad = dtr("Nacionalidad")
                Dato.NivelEstudios = dtr("NivelEstudios")
                Dato.Especialidad = ""
                Dato.Profesion = dtr("Profesion")
                Dato.SectorEmpresa = ""
                Dato.ProfesionConyuge = ""
                Dato.ComprasPorInternet = dtr("ComprasPorInternet")
                Dato.ResponsableDeLaCompra = dtr("ResponsableDeLaCompra")
                Dato.OtroPanelConsumidores = dtr("OtroPanelDeConsumidores")
                Dato.PersonasEnElHogar = dtr("PersonasEnElHogar")
                Dato.ComoNosHasConocido = dtr("ComoNosHasConocido")
                Dato.IngresosFamiliares = dtr("IngresosFamiliares")
                Dato.PersonasTrabajan = dtr("PersonasTrabajan")
                Dato.IBAN = dtr("CuentaBancaria")
                If IsDBNull(dtr("Online")) Then
                    Dato.Online = False
                Else
                    Dato.Online = dtr("Online")
                End If

                If IsDBNull(dtr("Domicilio")) Then
                    Dato.Domicilio = False
                Else
                    Dato.Domicilio = dtr("Domicilio")
                End If
                If IsDBNull(dtr("Presencial")) Then
                    Dato.Presencial = False
                Else
                    Dato.Presencial = dtr("Presencial")
                End If


                If IsDBNull(dtr("SoloEstudiosOnLine")) Then
                    Dato.SoloEstudiosOnLine = False
                Else
                    Dato.SoloEstudiosOnLine = dtr("SoloEstudiosOnLine")
                End If

                If IsDBNull(dtr("AceptaPoliticaPrivacidad")) Then
                    Dato.PoliticaPrivacidadAceptada = False
                Else
                    Dato.PoliticaPrivacidadAceptada = True
                End If


                If Not IsDBNull(dtr("FechaDeNacimiento")) Then
                    Dato.FechaDeNacimiento = dtr("FechaDeNacimiento")
                    Dato.AnoDeNacimiento = Year(dtr("FechaDeNacimiento"))
                    Dato.MesDeNacimiento = Month(dtr("FechaDeNacimiento"))
                    Dato.DiaDeNacimiento = Day(dtr("FechaDeNacimiento"))
                Else
                    Dato.AnoDeNacimiento = 0
                    Dato.MesDeNacimiento = 0
                    Dato.DiaDeNacimiento = 0
                End If

                Dim bdOtros As New BaseDatos
                Dim dtrOtros As SqlClient.SqlDataReader

                Dato.InfoHijos = New List(Of clInfoHijo)
                sel = "SELECT Contador, FechaDeNacimiento, Nombre,Apellido1,Apellido2, Sexo FROM Consumidores WHERE ContadorPadre  =  " & IdUsuarioAccede ' & " AND Baja = 0"
                dtrOtros = bdOtros.ExecuteReader(sel)
                If dtrOtros.HasRows Then
                    While dtrOtros.Read
                        Dato.InfoHijos.Add(New clInfoHijo(dtrOtros("Contador"), dtrOtros("Nombre"), dtrOtros("Apellido1"), dtrOtros("Apellido2"), dtrOtros("Sexo"), Year(dtrOtros("FechaDeNacimiento")), Day(dtrOtros("FechaDeNacimiento")), Month(dtrOtros("FechaDeNacimiento"))))
                    End While
                End If
                dtrOtros.Close()


                Dato.Disponiblidad = New List(Of String)
                sel = "SELECT Disponibilidad FROM ConsumidoresDisponibilidad WHERE ContadorConsumidores  =  " & IdUsuarioAccede
                dtrOtros = bdOtros.ExecuteReader(sel)
                If dtrOtros.HasRows Then
                    While dtrOtros.Read
                        Dato.Disponiblidad.Add(dtrOtros("Disponibilidad"))
                    End While
                End If
                dtrOtros.Close()

                Dato.AnimalesDomesticos = New List(Of String)
                'sel = "SELECT AnimalesDomesticos FROM ConsumidoresAnimales WHERE ContadorConsumidores  =  " & ContadorConsumidor
                'dtrOtros = bdOtros.ExecuteReader(sel)
                'If dtrOtros.HasRows Then
                '    While dtrOtros.Read
                '        Dato.AnimalesDomesticos.Add(dtrOtros("AnimalesDomesticos"))
                '    End While
                'End If
                'dtrOtros.Close()

                Dato.EstablecimientosDeCompra = New List(Of String)
                sel = "SELECT EstablecimientoDeCompra FROM ConsumidoresEstablecimiento WHERE ContadorConsumidores  =  " & IdUsuarioAccede
                dtrOtros = bdOtros.ExecuteReader(sel)
                If dtrOtros.HasRows Then
                    While dtrOtros.Read
                        Dato.EstablecimientosDeCompra.Add(dtrOtros("EstablecimientoDeCompra"))
                    End While
                End If
                dtrOtros.Close()



                Dato.Alergias2 = New List(Of clAlergias)
                sel = "SELECT ContadorAlergia, Descripcion FROM ConsumidoresAlergias WHERE ContadorConsumidores  =  " & IdUsuarioAccede
                dtrOtros = bdOtros.ExecuteReader(sel)
                If dtrOtros.HasRows Then
                    While dtrOtros.Read
                        Dato.Alergias2.Add(New clAlergias(dtrOtros("ContadorAlergia"), dtrOtros("Descripcion")))
                    End While
                End If
                dtrOtros.Close()


                Dato.PersonasConviven = New List(Of clPersonasConviven)
                sel = "SELECT Contador, isnull((SELECT Cuantos FROM ConsumidoresPersonasConviven C WHERE C.ContadorConsumidores = " & IdUsuarioAccede & " AND C.ContadorPersonasConviven = P.Contador),0) AS Cuantos, Texto FROM PersonasConviven P"
                dtrOtros = bdOtros.ExecuteReader(sel)
                If dtrOtros.HasRows Then
                    While dtrOtros.Read
                        Dato.PersonasConviven.Add(New clPersonasConviven(dtrOtros("Contador"), dtrOtros("Cuantos"), dtrOtros("Texto")))
                    End While
                End If
                dtrOtros.Close()


                Dato.ProductosPorcentajes = New List(Of clProductosPorcentajes)
                sel = "SELECT Contador, isnull((SELECT Cuantos FROM ConsumidoresProductosFamiliar C WHERE C.ContadorConsumidores = " & IdUsuarioAccede & " AND C.ContadorProductosFamiliar = P.Contador),0) AS Cuantos, Texto FROM ProductosFamiliar P"
                dtrOtros = bdOtros.ExecuteReader(sel)
                If dtrOtros.HasRows Then
                    While dtrOtros.Read
                        Dato.ProductosPorcentajes.Add(New clProductosPorcentajes(dtrOtros("Contador"), dtrOtros("Cuantos"), dtrOtros("Texto")))
                    End While
                End If
                dtrOtros.Close()

                Dato.HorariosDisponibles = New List(Of clHorariosDisponibles)
                sel = "SELECT ContadorDisponibilidad as Contador FROM ConsumidoresHorariosDisponibles P WHERE  ContadorConsumidores = " & IdUsuarioAccede
                dtrOtros = bdOtros.ExecuteReader(sel)
                If dtrOtros.HasRows Then
                    While dtrOtros.Read
                        Dato.HorariosDisponibles.Add(New clHorariosDisponibles(dtrOtros("Contador")))
                    End While
                End If
                dtrOtros.Close()

            End If

            dtr.Close()



            Return Dato



        Catch ex As Exception


            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try



    End Function

    Private Function ObtenerTexotOrigen()
        Dim Token As String = ""
        Dim Origen As String = ""
        Dim VersionApp As String = ""
        Dim Plataforma As String = ""
        Dim TextoOrigenTotal As String = ""
        Dim bd As BaseDatos

        Dim IdUsuarioAccede As Integer

        Try
            Dim Sel As String
            bd = New BaseDatos
            Token = WebOperationContext.Current.IncomingRequest.Headers("Authorization")
            If Not IsNothing(Token) AndAlso Token.Length > 6 Then
                Token = Token.Substring(6)
            Else
                Token = ""
            End If

            Sel = "SELECT Origen FROM UsuToken WHERE Token = '" & Token & "'"
            Origen = bd.Execute(Sel, False, "", False)
            IdUsuarioAccede = ObtenerIdUsuario()
            If Origen = "APP" Then
                Sel = "SELECT VersionApp FROM DipositivosConAConsumer WHERE ContadorConsumidor = " & IdUsuarioAccede
                VersionApp = bd.Execute(Sel, False, "", False)
                Sel = "SELECT Plataforma FROM DipositivosConAConsumer WHERE ContadorConsumidor = " & IdUsuarioAccede
                Plataforma = bd.Execute(Sel, False, "", False)
            End If

            TextoOrigenTotal = "Token: " & Token & " - Origen: " & Origen & " - VersionApp: " & VersionApp & " - Plataforma: " & Plataforma

        Catch ex2 As Exception
            TextoOrigenTotal = "Token: " & Token & " - Origen: " & Origen & " - VersionApp: " & VersionApp & " - Plataforma: " & Plataforma & "Error ObtenerTexotOrigen. " & ex2.Message
        End Try

        Return TextoOrigenTotal
    End Function
    Public Function EnviarAudio(ByVal Audio As clRespuestasAudios) As clResultado Implements IwsAConsumer.EnviarAudio



        Dim clResul As New clResultado

        Try


            Dim bd As BaseDatos
            Dim IdUsuarioAccede As Integer
            IdUsuarioAccede = ObtenerIdUsuario()
            Configurar()
            bd = New BaseDatos

            Dim sel As String = String.Empty
            sel = "INSERT INTO AudiosConsumidores (IdAudio, IdConsumidor, Texto, Fecha) VALUES (" &
                   Audio.IdAudio &
                   ", " & IdUsuarioAccede &
                   ", '" & pf_ReplaceComillas(Audio.Texto) & "'" &
                   ", GETDATE() " &
                   ")"

            bd.Execute(sel)

            bd.CerrarBD()


            clResul.Codigo = 0
            clResul.Mensaje = ""

            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()



            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try


    End Function
    Public Function ModificarConsumidor(ByVal InfoConsumidor As clInfoConsumidor) As clResultado Implements IwsAConsumer.ModificarConsumidor

        ' EscribirEnControl("InfoConsumidor.MesDeNacimiento.ToString " & InfoConsumidor.MesDeNacimiento.ToString)

        Dim Notas As String = ""

        Dim clResul As New clResultado

        Try

            'If Not IsNothing(InfoConsumidor.FechaDeNacimiento) AndAlso IsDate(InfoConsumidor.FechaDeNacimiento) Then

            'Else

            Dim strFechaNacimiento As String = ""
            Notas = "1. strFechaNacimiento : " & strFechaNacimiento & " Consumidor : " & InfoConsumidor.Nombre & " Contador : " & InfoConsumidor.Contador

            If IsNothing(InfoConsumidor.DiaDeNacimiento) Or IsNothing(InfoConsumidor.MesDeNacimiento) Or IsNothing(InfoConsumidor.AnoDeNacimiento) Then
                strFechaNacimiento = ""
            Else
                strFechaNacimiento = InfoConsumidor.DiaDeNacimiento.ToString & "/" & InfoConsumidor.MesDeNacimiento.ToString & "/" & InfoConsumidor.AnoDeNacimiento.ToString
            End If



            Notas = "2. strFechaNacimiento : " & strFechaNacimiento & " Consumidor : " & InfoConsumidor.Nombre & " Contador : " & InfoConsumidor.Contador

            If Not IsDate(strFechaNacimiento) Then
                clResul.Codigo = -9
                clResul.Mensaje = "La fecha de nacimiento no es correcta"
                Return clResul
            End If

            Notas = "3. strFechaNacimiento : " & strFechaNacimiento & " Consumidor : " & InfoConsumidor.Nombre & " Contador : " & InfoConsumidor.Contador
            InfoConsumidor.FechaDeNacimiento = CDate(strFechaNacimiento)
            '  End If

            Notas = "4. strFechaNacimiento : " & strFechaNacimiento & " Consumidor : " & InfoConsumidor.Nombre & " Contador : " & InfoConsumidor.Contador
            If Not IsNothing(InfoConsumidor.NIF) AndAlso InfoConsumidor.NIF <> "" Then


                Try
                    If Not NumeroNIF.CompruebaNif(InfoConsumidor.NIF).EsCorrecto Then
                        clResul.Codigo = -1
                        clResul.Mensaje = "El DNI no es correcto"
                        Return clResul
                    End If
                Catch ex As Exception

                    clResul.Codigo = -1
                    If InfoConsumidor.NIF.Length < 9 Then
                        clResul.Mensaje = "El DNI no es correcto"
                    Else
                        clResul.Mensaje = "El DNI no es correcto. Asegúrsese de que no falta ningún dígito"
                    End If

                    Return clResul
                End Try
            End If


            If IsNothing(InfoConsumidor.NIF) Then
                InfoConsumidor.NIF = ""
            Else
                InfoConsumidor.NIF = InfoConsumidor.NIF.Trim
            End If
            If IsNothing(InfoConsumidor.Nacionalidad) Then
                InfoConsumidor.Nacionalidad = ""
            Else
                InfoConsumidor.Nacionalidad = InfoConsumidor.Nacionalidad.Trim
            End If
            If IsNothing(InfoConsumidor.Sexo) Then
                InfoConsumidor.Sexo = ""
            Else
                InfoConsumidor.Sexo = InfoConsumidor.Sexo.Trim
            End If

            If IsNothing(InfoConsumidor.IBAN) Then
                InfoConsumidor.IBAN = ""
            Else
                InfoConsumidor.IBAN = InfoConsumidor.IBAN.Trim
            End If

            If Not IsNothing(InfoConsumidor.IBAN) AndAlso InfoConsumidor.IBAN <> "" Then
                If Not Funciones.ValidarCuentaBancaria(InfoConsumidor.IBAN) Then
                    clResul.Codigo = -1
                    clResul.Mensaje = "El IBAN no es correcto"
                    Return clResul
                End If
            End If



            Dim bd As BaseDatos


            Configurar()
            bd = New BaseDatos

            Dim sel As String = String.Empty

            If IsNothing(InfoConsumidor.Provincia) Then
                InfoConsumidor.Provincia = ""
            End If

            If IsNothing(InfoConsumidor.Poblacion) Then
                InfoConsumidor.Poblacion = ""
            End If

            If IsNothing(InfoConsumidor.CodPostal) Then
                InfoConsumidor.CodPostal = ""
            End If

            If IsNothing(InfoConsumidor.IBAN) Then
                InfoConsumidor.IBAN = ""
            End If

            If IsNothing(InfoConsumidor.Online) Then
                InfoConsumidor.Online = False
            End If

            If IsNothing(InfoConsumidor.Domicilio) Then
                InfoConsumidor.Domicilio = False
            End If

            If IsNothing(InfoConsumidor.Presencial) Then
                InfoConsumidor.Presencial = False
            End If

            InfoConsumidor.Ciudad = InfoConsumidor.Provincia

            Dim TrozoConocido As String = ""
            Dim TrozoActualizacionWeb As String = ""

            Notas = "5. strFechaNacimiento : " & strFechaNacimiento & " Consumidor : " & InfoConsumidor.Nombre & " Contador : " & InfoConsumidor.Contador


            'If InfoConsumidor.ComoNosHasConocido.ToUpper.Contains("CAMPAÑA") Then
            '    sel = "INSERT INTO Campanas (Fecha, ContadorConsumidor,Campana) VALUES (GETDATE()," & InfoConsumidor.Contador & ", '" & Funciones.pf_ReplaceComillas(InfoConsumidor.ComoNosHasConocido.ToUpper) & "')"
            '    bd.Execute(Sel,,, False)

            '    sel = "UPDATE ConsumidoresValidacionEmail SET Valido = 'SI', ComoActualiza = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.ComoNosHasConocido.ToUpper) & "' WHERE ContadorConsumidor = " & InfoConsumidor.Contador
            '    bd.Execute(Sel,,, False)
            'Else
            '    TrozoConocido = ", ComoNosHasConocido = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.ComoNosHasConocido.ToUpper) & "'"
            '    TrozoActualizacionWeb = ", FechaActualizacionDatosWeb  = GETDATE()"

            '    sel = "UPDATE ConsumidoresValidacionEmail SET Valido = 'SI', ComoActualiza = 'WEB' WHERE ContadorConsumidor = " & InfoConsumidor.Contador
            '    bd.Execute(Sel,,, False)

            'End If
            If IsNothing(InfoConsumidor.Apellido1) Then
                InfoConsumidor.Apellido1 = ""
            End If

            If IsNothing(InfoConsumidor.Apellido2) Then
                InfoConsumidor.Apellido2 = ""
            End If

            Dim TextoFechaNacimiento As String = ""

            If strFechaNacimiento <> "" Then
                TextoFechaNacimiento = ", FechaDeNacimiento = '" & Microsoft.VisualBasic.Format(InfoConsumidor.FechaDeNacimiento, "yyyyMMdd") & "'"
            Else
                TextoFechaNacimiento = ", NULL "
            End If

            sel = "UPDATE Consumidores SET Nombre = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.Nombre.ToUpper.Trim) & "'" &
                                           ", Apellido1 = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.Apellido1.ToUpper.Trim) & "'" &
                                           ", Apellido2 = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.Apellido2.ToUpper.Trim) & "'" &
                                           ", NIF = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.NIF.ToUpper.Trim) & "'" &
                                           ", Sexo = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.Sexo.ToUpper.Trim) & "'" &
                                           TextoFechaNacimiento &
                                           ", Nacionalidad = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.Nacionalidad.ToUpper.Trim) & "'" &
                                           ", EstadoCivil = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.EstadoCivil.ToUpper.Trim) & "'" &
                                           ", Direccion = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.Direccion.ToUpper.Trim) & "'" &
                                           ", Provincia = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.Provincia.ToUpper.Trim) & "'" &
                                           ", Poblacion = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.Poblacion.ToUpper.Trim) & "'" &
                                           ", CodigoPostal = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.CodPostal.ToUpper.Trim) & "'" &
                                           ", NivelEstudios = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.NivelEstudios.ToUpper.Trim) & "'" &
                                           ", Profesion = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.Profesion.ToUpper.Trim) & "'" &
                                           ", SectorEmpresa = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.SectorEmpresa.ToUpper.Trim) & "'" &
                                           ", ComprasPorInternet = " & Funciones.pf_ReplaceTrueFalse(InfoConsumidor.ComprasPorInternet) &
                                           ", ResponsableDeLaCompra = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.ResponsableDeLaCompra.ToUpper.Trim) & "'" &
                                           ", TelefonoMovil = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.TelefonoMovil.ToUpper.Trim) & "'" &
                                           ", TelefonoFijo = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.TelefonoFijo.ToUpper.Trim) & "'" &
                                           ", Email = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.Email.ToUpper.Trim) & "'" &
                                           ", PersonasEnElHogar =  " & InfoConsumidor.PersonasEnElHogar &
                                           ", ComoNosHasConocido = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.ComoNosHasConocido.ToUpper) & "'" &
                                           ", Ciudad = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.Ciudad.ToUpper.Trim) & "'" &
                                           ", FechaActualizacionDatosWeb  = GETDATE() " &
                                           ", IngresosFamiliares =  " & InfoConsumidor.IngresosFamiliares &
                                           ", PersonasTrabajan = " & InfoConsumidor.PersonasTrabajan &
                                           ", CuentaBancaria = '" & Funciones.pf_ReplaceComillas(InfoConsumidor.IBAN.ToUpper.Trim) & "'" &
                                           ", SoloEstudiosOnLine = " & pf_ReplaceTrueFalse(InfoConsumidor.SoloEstudiosOnLine) &
                                           ", Online = " & pf_ReplaceTrueFalse(InfoConsumidor.Online) &
                                           ", Domicilio = " & pf_ReplaceTrueFalse(InfoConsumidor.Domicilio) &
                                           ", Presencial = " & pf_ReplaceTrueFalse(InfoConsumidor.Presencial) &
                                           " WHERE Contador = " & InfoConsumidor.Contador


            bd.Execute(sel, , , False)

            ' EscribirEnControl("Actu Consu: " & sel)

            If InfoConsumidor.AceptaPoliticaPrivacidad Then
                sel = "UPDATE Consumidores SET AceptaPoliticaPrivacidad = GETDATE(),AceptaUsuDatosEncuestas = GETDATE() " &
                                          " WHERE Contador = " & InfoConsumidor.Contador & " AND AceptaPoliticaPrivacidad IS NULL"
                bd.Execute(sel, , , False)
            End If



            AltaConsumidorAuxiliares(InfoConsumidor)

            'sel = "DELETE FROM ConsumidoresDisponibilidad WHERE ContadorConsumidores = " & InfoConsumidor.Contador
            'bd.Execute(Sel,,, False)

            'For Each s In InfoConsumidor.Disponiblidad
            '    sel = "INSERT INTO ConsumidoresDisponibilidad (ContadorConsumidores, Disponibilidad) VALUES (" & InfoConsumidor.Contador & ", '" & s & "')"
            '    bd.Execute(Sel,,, False)
            'Next


            'sel = "DELETE FROM ConsumidoresAnimales WHERE ContadorConsumidores = " & InfoConsumidor.Contador
            'bd.Execute(Sel,,, False)

            'For Each s In InfoConsumidor.AnimalesDomesticos
            '    sel = "INSERT INTO ConsumidoresAnimales (ContadorConsumidores, AnimalesDomesticos) VALUES (" & InfoConsumidor.Contador & ", '" & s & "')"
            '    bd.Execute(Sel,,, False)
            'Next
            'Eliminar hijos (Dar de baja)
            Dim IdsPasados As New List(Of Integer)
            Dim IdsHiosCreados As New List(Of Integer)

            Dim Existentes As New List(Of Integer)
            sel = "SELECT Contador FROM Consumidores WHERE ContadorPadre = " & InfoConsumidor.Contador
            bd.LlenarDataSet(sel, "T")

            For i = 0 To bd.ds.Tables(0).Rows.Count - 1
                Existentes.Add(bd.ds.Tables(0).Rows(i)("Contador"))
            Next


            For Each s In InfoConsumidor.InfoHijos
                IdsPasados.Add(s.Contador)
            Next
            Dim AEliminar As List(Of Integer) = Existentes.Except(IdsPasados).ToList()

            For i = 0 To AEliminar.Count - 1
                'sel = "UPDATE Consumidores SET Baja = 1 WHERE Contador = " & AEliminar(i)
                sel = "SELECT COUNT(*) FROM ConsumidorEstudioEstado WHERE ContadorConsumidor = " & AEliminar(i)
                Dim Cua As Integer
                Cua = bd.Execute(sel, False,, False)
                If Cua = 0 Then
                    sel = "DELETE FROM Consumidores WHERE Contador = " & AEliminar(i)
                    bd.Execute(sel,,, False)
                End If

            Next
            'fin Eliminar hijos (Dar de baja)





            For Each s In InfoConsumidor.InfoHijos

                Notas = "6. strFechaNacimiento : " & strFechaNacimiento & " Consumidor : " & InfoConsumidor.Nombre & " Contador : " & InfoConsumidor.Contador & " Nombre Hijo : " & s.Nombre
                strFechaNacimiento = s.DiaDeNacimiento.ToString & "/" & s.MesDeNacimiento.ToString & "/" & s.AnoDeNacimiento.ToString


                Notas = "7. strFechaNacimiento : " & strFechaNacimiento & " Consumidor : " & InfoConsumidor.Nombre & " Contador : " & InfoConsumidor.Contador
                s.FechaDeNacimiento = CDate(strFechaNacimiento)
                Notas = "8. strFechaNacimiento : " & strFechaNacimiento & " Consumidor : " & InfoConsumidor.Nombre & " Contador : " & InfoConsumidor.Contador

                If s.Contador = 0 Then
                    Dim DatosAPasar As New clInfoConsumidor

                    If IsNothing(s.Apellido1) Then
                        s.Apellido1 = ""
                    End If

                    If IsNothing(s.Apellido2) Then
                        s.Apellido2 = ""
                    End If


                    DatosAPasar.Nombre = s.Nombre
                    DatosAPasar.Apellido1 = s.Apellido1
                    DatosAPasar.Apellido2 = s.Apellido2
                    DatosAPasar.Sexo = s.Sexo
                    DatosAPasar.FechaDeNacimiento = s.FechaDeNacimiento
                    DatosAPasar.TipoAlta = InfoConsumidor.TipoAlta
                    DatosAPasar.ContadorPadre = InfoConsumidor.Contador
                    DatosAPasar.Hijo = True
                    DatosAPasar.DiaDeNacimiento = s.DiaDeNacimiento
                    DatosAPasar.MesDeNacimiento = s.MesDeNacimiento
                    DatosAPasar.AnoDeNacimiento = s.AnoDeNacimiento
                    DatosAPasar.Ciudad = InfoConsumidor.Ciudad
                    DatosAPasar.Provincia = InfoConsumidor.Provincia
                    DatosAPasar.NIF = ""
                    DatosAPasar.Nacionalidad = InfoConsumidor.Nacionalidad
                    DatosAPasar.Profesion = ""
                    DatosAPasar.NivelEstudios = ""
                    DatosAPasar.ProfesionConyuge = ""
                    DatosAPasar.ResponsableDeLaCompra = ""
                    DatosAPasar.TelefonoMovil = ""
                    DatosAPasar.Email = ""

                    Dim ResultAltaHijo As clResultado
                    ResultAltaHijo = AltaConsumidor(DatosAPasar)
                    IdsHiosCreados.Add(ResultAltaHijo.InformacionAdicional)
                    IdsPasados.Add(ResultAltaHijo.InformacionAdicional)
                Else



                    sel = "UPDATE Consumidores SET Nombre = '" & pf_ReplaceComillas(s.Nombre) & "'" &
                            ", Apellido1 = '" & pf_ReplaceComillas(s.Apellido1) & "'" &
                            ", Apellido2 = '" & pf_ReplaceComillas(s.Apellido2) & "'" &
                            ", FechaDeNacimiento = '" & Microsoft.VisualBasic.Format(s.FechaDeNacimiento, "yyyyMMdd") & "'" &
                            ", Sexo = '" & pf_ReplaceComillas(s.Sexo) & "'" &
                            " WHERE Contador = " & s.Contador
                    bd.Execute(sel,,, False)

                End If
            Next

            Dim NombresHijosMal As New List(Of String)
            For i = 0 To IdsHiosCreados.Count - 1
                sel = "SELECT Nombre + ' ' + Apellido1 + ' ' +  Apellido2 as NombreConsumidor FROM Consumidores " &
                    " WHERE UPPER(Nombre) = (SELECT Nombre FROM Consumidores WHERE Contador = " & IdsHiosCreados(i) & ") " &
                    " AND UPPER(Apellido1) = (SELECT Apellido1 FROM Consumidores WHERE Contador = " & IdsHiosCreados(i) & ") " &
                    " AND UPPER(Apellido2) = (SELECT Apellido2 FROM Consumidores WHERE Contador = " & IdsHiosCreados(i) & ") " &
                    " AND UPPER(FechaDeNacimiento) = (SELECT FechaDeNacimiento FROM Consumidores WHERE Contador = " & IdsHiosCreados(i) & ") " &
                    " AND Contador <> " & IdsHiosCreados(i)
                Dim Nombre As String = bd.Execute(sel, False, "", False)
                If Nombre <> "" Then
                    NombresHijosMal.Add(Nombre)
                    sel = "DELETE FROM Consumidores WHERE Contador = " & IdsHiosCreados(i)
                    bd.Execute(sel,  , "", False)
                End If

            Next


            bd.CerrarBD()

            If NombresHijosMal.Count > 0 Then
                clResul.Codigo = -1
                If NombresHijosMal.Count = 1 Then
                    clResul.Mensaje = "No se pudo dar de alta a " & NombresHijosMal(0) & " porque ya existe en la base de datos"
                Else
                    clResul.Mensaje = "No se pudo dar de alta a los siguientes hijos porque ya existen en la base de datos"
                    For i = 0 To NombresHijosMal.Count - 1
                        clResul.Mensaje = clResul.Mensaje & vbCrLf & NombresHijosMal(i)
                    Next
                End If

            Else
                clResul.Codigo = 0
                clResul.Mensaje = ""
            End If



            'If Resultado > 0 Then
            '    clResul.Mensaje = "ALTA CORRECTA"
            'Else
            '    clResul.Mensaje = "Error al dar de alta el consumidor"
            'End If

            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()



            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message & " Notas: " & Notas

            EscribeLog(clResul.Mensaje & vbCrLf, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try


    End Function

    Public Function PrevioBaja(Codigo As String) As clResultado Implements IwsAConsumer.PrevioBaja

        Dim clResul As New clResultado
        Dim sel As String = String.Empty

        Try
            EscribirEnControl("Previa Baja cod antes: " & Codigo)
            Try
                Codigo = Encriptacion.DesEncriptar(Codigo, "LAMBDAPI")
            Catch ex As Exception
                clResul.Codigo = -4
                clResul.Mensaje = "El código no es válido"
                Return clResul
            End Try
            EscribirEnControl("Previa Baja cod despues: " & Codigo)
            clResul.Codigo = 0
            clResul = ObtenerTokenTemporal(Codigo, -9)
            clResul.InformacionAdicional = ""




            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try





    End Function

    Public Function SolicitarBaja(TipoBaja As String) As clResultado Implements IwsAConsumer.SolicitarBaja

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos

        Try
            Dim IdUsuarioAccede As Integer
            IdUsuarioAccede = ObtenerIdUsuario()

            Configurar()
            bd = New BaseDatos

            Dim aff As Integer

            If IsNothing(TipoBaja) Then
                TipoBaja = ""
            End If

            sel = "UPDATE Consumidores SET Baja = 1,TipoBaja = '" & TipoBaja & "', FechaSolicitudBajaInternet = GETDATE() WHERE Contador = " & IdUsuarioAccede
            aff = bd.Execute(sel)



            If aff = 1 Then
                clResul.Codigo = 0
                clResul.Mensaje = ""
            Else
                clResul.Codigo = -1
                clResul.Mensaje = "No se pudo completar el proceso de baja"
            End If

            sel = "DELETE FROM PrevioBaja WHERE Id = " & IdUsuarioAccede
            bd.Execute(sel)

            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try





    End Function
    Private Sub AltaConsumidorAuxiliares(ByVal InfoConsumidor As clInfoConsumidor)

        Dim Sel As String
        Dim bd As New BaseDatos

        Sel = "DELETE FROM ConsumidoresEstablecimiento WHERE ContadorConsumidores = " & InfoConsumidor.Contador
        bd.Execute(Sel,,, False)

        For Each s In InfoConsumidor.EstablecimientosDeCompra
            Sel = "INSERT INTO ConsumidoresEstablecimiento (ContadorConsumidores, EstablecimientoDeCompra) VALUES (" & InfoConsumidor.Contador & ", '" & s & "')"
            Try
                bd.Execute(Sel,,, False)
            Catch ex As Exception
                Dim NombreFuncion As String = ObtenerNombreFuncion()
                EscribirEnControl("Error " & NombreFuncion & ": " & Sel)
                Dim clResul As New clResultado
                clResul.Codigo = GL_CodigoErrorGeneral
                clResul.Mensaje = "Cuantos " & InfoConsumidor.EstablecimientosDeCompra.Count & " -" & ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message
                EscribeLog(clResul.Mensaje & vbCrLf & Sel, , clResul.Codigo)
            End Try
        Next

        Sel = "DELETE FROM ConsumidoresAlergias WHERE ContadorConsumidores = " & InfoConsumidor.Contador
        bd.Execute(Sel,,, False)

        For Each s In InfoConsumidor.Alergias2
            Sel = "INSERT INTO ConsumidoresAlergias (ContadorConsumidores, ContadorAlergia, Descripcion) VALUES (" & InfoConsumidor.Contador & ", " & s.Contador & ", '" & Funciones.pf_ReplaceComillas(s.Descripcion) & "')"
            Try
                bd.Execute(Sel,,, False)
            Catch ex As Exception
                Dim NombreFuncion As String = ObtenerNombreFuncion()
                EscribirEnControl("Error " & NombreFuncion & ": " & Sel)
                Dim clResul As New clResultado
                clResul.Codigo = GL_CodigoErrorGeneral
                clResul.Mensaje = "Cuantos " & InfoConsumidor.Alergias2.Count & " -" & ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message
                EscribeLog(clResul.Mensaje & vbCrLf & Sel, , clResul.Codigo)
            End Try
        Next

        Sel = "DELETE FROM ConsumidoresHorariosDisponibles WHERE ContadorConsumidores = " & InfoConsumidor.Contador
        bd.Execute(Sel,,, False)

        For Each s In InfoConsumidor.HorariosDisponibles
            Sel = "INSERT INTO ConsumidoresHorariosDisponibles (ContadorConsumidores, ContadorDisponibilidad) VALUES (" & InfoConsumidor.Contador & ", " & s.Contador & " )"
            Try
                bd.Execute(Sel,,, False)
            Catch ex As Exception
                Dim NombreFuncion As String = ObtenerNombreFuncion()
                EscribirEnControl("Error " & NombreFuncion & ": " & Sel)
                Dim clResul As New clResultado
                clResul.Codigo = GL_CodigoErrorGeneral
                clResul.Mensaje = "Cuantos " & InfoConsumidor.HorariosDisponibles.Count & " -" & ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message
                EscribeLog(clResul.Mensaje & vbCrLf & Sel, , clResul.Codigo)
            End Try
        Next


        Sel = "DELETE FROM ConsumidoresPersonasConviven WHERE ContadorConsumidores = " & InfoConsumidor.Contador
        bd.Execute(Sel,,, False)

        For Each s In InfoConsumidor.PersonasConviven
            Sel = "INSERT INTO ConsumidoresPersonasConviven (ContadorConsumidores, ContadorPersonasConviven,Cuantos) VALUES (" & InfoConsumidor.Contador & ", " & s.Contador & ", " & s.Cuantos & ")"
            Try
                bd.Execute(Sel,,, False)
            Catch ex As Exception
                Dim NombreFuncion As String = ObtenerNombreFuncion()
                EscribirEnControl("Error  " & NombreFuncion & ": " & Sel)
                Dim clResul As New clResultado
                clResul.Codigo = GL_CodigoErrorGeneral
                clResul.Mensaje = "Cuantos " & InfoConsumidor.PersonasConviven.Count & " -" & ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

                EscribeLog(clResul.Mensaje & vbCrLf & Sel, , clResul.Codigo)
            End Try
        Next


        Sel = "DELETE FROM ConsumidoresProductosFamiliar WHERE ContadorConsumidores = " & InfoConsumidor.Contador
        bd.Execute(Sel,,, False)

        For Each s In InfoConsumidor.ProductosPorcentajes
            Sel = "INSERT INTO ConsumidoresProductosFamiliar (ContadorConsumidores, ContadorProductosFamiliar,Cuantos) VALUES (" & InfoConsumidor.Contador & ", " & s.Contador & ", " & s.Cuantos & ")"

            Try
                bd.Execute(Sel,,, False)
            Catch ex As Exception
                Dim NombreFuncion As String = ObtenerNombreFuncion()
                EscribirEnControl("Error " & NombreFuncion & ": " & Sel)
                Dim clResul As New clResultado
                clResul.Codigo = GL_CodigoErrorGeneral
                clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message
                clResul.Mensaje = "Cuantos " & InfoConsumidor.PersonasConviven.Count & " -" & ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message
                EscribeLog(clResul.Mensaje & vbCrLf & Sel, , clResul.Codigo)
            End Try



        Next

        bd.CerrarBD()
    End Sub
    Public Function AltaConsumidor(ByVal InfoConsumidor As clInfoConsumidor) As clResultado Implements IwsAConsumer.AltaConsumidor


        Dim clResul As New clResultado
        Dim sel As String = String.Empty


        Dim strFechaNacimiento As String

        Dim bd As BaseDatos

        Try
            Configurar()
            bd = New BaseDatos

            Dim IdUsuarioAccede As Integer
            IdUsuarioAccede = ObtenerIdUsuario()

            sel = "SELECT Email FROM ConsumidoresPteRegistro WHERE Id = " & IdUsuarioAccede
            Dim EmailOriginial As String = bd.Execute(sel, False, "", False)

            If EmailOriginial.Trim.ToUpper <> InfoConsumidor.Email.Trim.ToUpper Then
                clResul.Codigo = -1
                clResul.Mensaje = "El Email no coincide con el email original"
                Return clResul
            End If

            If Not IsNothing(InfoConsumidor.NIF) AndAlso InfoConsumidor.NIF <> "" Then
                sel = "SELECT COUNT(*) FROM Consumidores WHERE NIF = '" & pf_ReplaceComillas(InfoConsumidor.NIF) & "'"
                Dim CuantosEmails As String = bd.Execute(sel, False, "", False)

                If CuantosEmails > 0 Then
                    clResul.Codigo = -1
                    clResul.Mensaje = "Ya existe un consumidor con el DNI/NIE indicado"
                    Return clResul
                End If
            End If

            If IsNothing(InfoConsumidor.DiaDeNacimiento) Or IsNothing(InfoConsumidor.MesDeNacimiento) Or IsNothing(InfoConsumidor.AnoDeNacimiento) Then
                strFechaNacimiento = ""
            Else
                strFechaNacimiento = InfoConsumidor.DiaDeNacimiento.ToString & "/" & InfoConsumidor.MesDeNacimiento.ToString & "/" & InfoConsumidor.AnoDeNacimiento.ToString
            End If


            If IsNothing(InfoConsumidor.NIF) Then
                InfoConsumidor.NIF = ""
            Else
                InfoConsumidor.NIF = InfoConsumidor.NIF.Trim
            End If
            If IsNothing(InfoConsumidor.Nacionalidad) Then
                InfoConsumidor.Nacionalidad = ""
            Else
                InfoConsumidor.Nacionalidad = InfoConsumidor.Nacionalidad.Trim
            End If
            If IsNothing(InfoConsumidor.Sexo) Then
                InfoConsumidor.Sexo = ""
            Else
                InfoConsumidor.Sexo = InfoConsumidor.Sexo.Trim
            End If

            If IsNothing(InfoConsumidor.Provincia) Then
                InfoConsumidor.Provincia = ""
            End If

            If IsNothing(InfoConsumidor.Poblacion) Then
                InfoConsumidor.Poblacion = ""
            End If

            If IsNothing(InfoConsumidor.CodPostal) Then
                InfoConsumidor.CodPostal = ""
            End If

            If IsNothing(InfoConsumidor.MotivoNoAPP) Then
                InfoConsumidor.MotivoNoAPP = ""
            End If

            If IsNothing(InfoConsumidor.TelefonoFijo) Then
                InfoConsumidor.TelefonoFijo = ""
            End If

            If IsNothing(InfoConsumidor.IBAN) Then
                InfoConsumidor.IBAN = ""
            End If

            If IsNothing(InfoConsumidor.ClaveAPP) Then
                InfoConsumidor.ClaveAPP = ""
            End If

            If Not IsNothing(InfoConsumidor.NIF) AndAlso InfoConsumidor.NIF <> "" Then

                Try
                    If Not NumeroNIF.CompruebaNif(InfoConsumidor.NIF).EsCorrecto Then
                        clResul.Codigo = -1
                        clResul.Mensaje = "El DNI no es correcto"
                        Return clResul
                    End If
                Catch ex As Exception

                    clResul.Codigo = -1
                    If InfoConsumidor.NIF.Length < 9 Then
                        clResul.Mensaje = "El DNI no es correcto"
                    Else
                        clResul.Mensaje = "El DNI no es correcto. Asegúrsese de que no falta ningún dígito"
                    End If

                    Return clResul
                End Try
            End If


            If Not IsNothing(InfoConsumidor.IBAN) AndAlso InfoConsumidor.IBAN <> "" Then
                If Not Funciones.ValidarCuentaBancaria(InfoConsumidor.IBAN) Then
                    clResul.Codigo = -1
                    clResul.Mensaje = "El IBAN no es correcto"
                    Return clResul
                End If
            End If
            InfoConsumidor.Ciudad = InfoConsumidor.Provincia

            If IsNothing(InfoConsumidor.Online) Then
                InfoConsumidor.Online = False
            End If

            If IsNothing(InfoConsumidor.Domicilio) Then
                InfoConsumidor.Domicilio = False
            End If

            If IsNothing(InfoConsumidor.Presencial) Then
                InfoConsumidor.Presencial = False
            End If

            'InfoConsumidor.ClaveAPP = Encriptacion.Encriptar(InfoConsumidor.ClaveAPP, "LAMBDAPI")

            Dim Res As clResultado
            Res = InsertarConsumidor(InfoConsumidor, True)

            If Res.Codigo < 0 Then
                Return Res
            End If

            InfoConsumidor.Contador = Res.Codigo

            If InfoConsumidor.Hijo Then

            Else
                AltaConsumidorAuxiliares(InfoConsumidor)
            End If



            sel = "UPDATE ConsumidoresPteRegistro SET TokenTemporal = '',PendienteCompletarRegistro=0,FechaAltaDefinitiva = GETDATE() WHERE Id = " & IdUsuarioAccede
            bd.Execute(sel,,, False)

            clResul.Mensaje = ObtenerToken(InfoConsumidor.Email, Encriptacion.DesEncriptar(InfoConsumidor.ClaveAPP.Trim, "LAMBDAPI"), "WEB").Token
            clResul.Mensaje = Replace(clResul.Mensaje, "=", "%3D")


            bd.CerrarBD()


            clResul.Codigo = 0
            clResul.InformacionAdicional = InfoConsumidor.Contador

            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try





    End Function
    Private Function InsertarConsumidor(InfoConsumidor As clInfoConsumidor, EnviarEmailBienvenida As Boolean) As clResultado

        Dim Sel As String
        Dim bd As New BaseDatos

        Dim Res As New clResultado

        Try

            Dim TxtFechaAceptaUsuDatosEncuestas As String
            Dim TxtFechaAceptaPoliticaPrivacidad As String

            If InfoConsumidor.AceptaUsuDatosEncuestas Then
                TxtFechaAceptaUsuDatosEncuestas = " GETDATE() "
            Else
                TxtFechaAceptaUsuDatosEncuestas = "NULL"
            End If

            If InfoConsumidor.AceptaPoliticaPrivacidad Then
                TxtFechaAceptaPoliticaPrivacidad = " GETDATE() "
            Else
                TxtFechaAceptaPoliticaPrivacidad = "NULL"
            End If

            Dim TextoFechaNacimiento As String
            If IsNothing(InfoConsumidor.DiaDeNacimiento) Or IsNothing(InfoConsumidor.MesDeNacimiento) Or IsNothing(InfoConsumidor.AnoDeNacimiento) Then
                TextoFechaNacimiento = ", NULL "
            Else
                TextoFechaNacimiento = ",'" & Microsoft.VisualBasic.Format(InfoConsumidor.FechaDeNacimiento, "yyyyMMdd") & "'"
            End If


            If IsNothing(InfoConsumidor.NIF) Then
                InfoConsumidor.NIF = ""
            Else
                InfoConsumidor.NIF = InfoConsumidor.NIF.Trim
            End If
            If IsNothing(InfoConsumidor.Nacionalidad) Then
                InfoConsumidor.Nacionalidad = ""
            Else
                InfoConsumidor.Nacionalidad = InfoConsumidor.Nacionalidad.Trim
            End If
            If IsNothing(InfoConsumidor.Sexo) Then
                InfoConsumidor.Sexo = ""
            Else
                InfoConsumidor.Sexo = InfoConsumidor.Sexo.Trim
            End If

            Sel = "SELECT ISNULL(MAX(Contador),0) FROM Consumidores"
            InfoConsumidor.Contador = bd.Execute(Sel, False,, False) + 1

            If InfoConsumidor.Hijo Then
                InfoConsumidor.Email = InfoConsumidor.Contador & "@ainia.es"
            End If

            If IsNothing(InfoConsumidor.Apellido1) Then
                InfoConsumidor.Apellido1 = ""
            End If

            If IsNothing(InfoConsumidor.Apellido2) Then
                InfoConsumidor.Apellido2 = ""
            End If

            If IsNothing(InfoConsumidor.NivelEstudios) Then
                InfoConsumidor.NivelEstudios = ""
            End If

            If IsNothing(InfoConsumidor.Profesion) Then
                InfoConsumidor.Profesion = ""
            End If


            If IsNothing(InfoConsumidor.ResponsableDeLaCompra) Then
                InfoConsumidor.ResponsableDeLaCompra = ""
            End If

            If IsNothing(InfoConsumidor.Apellido2) Then
                InfoConsumidor.Apellido2 = ""
            End If


            If IsNothing(InfoConsumidor.Online) Then
                InfoConsumidor.Online = False
            End If

            If IsNothing(InfoConsumidor.Domicilio) Then
                InfoConsumidor.Domicilio = False
            End If

            If IsNothing(InfoConsumidor.Presencial) Then
                InfoConsumidor.Presencial = False
            End If

            Sel = "INSERT INTO Consumidores (" &
         " [Contador],FechaDeInscripcion, [Ciudad], [Nombre],Apellido1,Apellido2 ,[NIF], [Sexo], [FechaDeNacimiento], [Nacionalidad], [EstadoCivil] " &
         " ,[Direccion],[Provincia],[Poblacion],[CodigoPostal],[NivelEstudios]" &
         " ,[Profesion],[Especialidad],[SectorEmpresa],[ProfesionConyuge] " &
         " ,[ComprasPorInternet],[ResponsableDeLaCompra],[TelefonoMovil],[TelefonoFijo]" &
         " ,[Email],[OtroPanelDeConsumidores],[PersonasEnElHogar],[ComoNosHasConocido]" &
         " , [BloqueoTemporal],[Baja],[Observaciones]" &
         " ,[FechaUltimaModificacion],[UsuarioUltimaModificacion],[TipoAlta],[CuentaBancaria],[Panel] " &
         " ,APP,FechaAltaAPP,ClaveAPP,APPActiva,MotivoNoAPP,IngresosFamiliares,PersonasTrabajan " &
         " ,WhatsApp,Hijo,ContadorPadre,SoloEstudiosOnLine,FechaAltaAPPAConsumer,APPAConsumerActiva,AceptaPoliticaPrivacidad,AceptaUsuDatosEncuestas" &
         " ,Online,Domicilio,Presencial,TipoBaja " &
         " ) " &
         " VALUES (" &
         InfoConsumidor.Contador &
         ", GETDATE() " &
         ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.Ciudad.ToUpper.Trim) & "'" &
         ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.Nombre.ToUpper.Trim) & "'" &
         ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.Apellido1.ToUpper.Trim) & "'" &
         ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.Apellido2.ToUpper.Trim) & "'" &
         ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.NIF.ToUpper.Trim) & "'" &
         ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.Sexo.ToUpper.Trim) & "'" &
         TextoFechaNacimiento &
         ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.Nacionalidad.Trim) & "'" &
         ",'',''" &
          ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.Ciudad.ToUpper.Trim) & "'" &
          ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.Poblacion.ToUpper.Trim) & "'" &
          ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.CodPostal.ToUpper.Trim) & "'" &
          ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.NivelEstudios.Trim) & "'" &
           ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.Profesion.Trim) & "'" &
           ",'','','' " &
           ", " & pf_ReplaceTrueFalse(InfoConsumidor.ComprasPorInternet) &
           ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.ResponsableDeLaCompra.Trim) & "'" &
           ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.TelefonoMovil.ToUpper.Trim) & "'" &
           ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.TelefonoFijo.ToUpper.Trim) & "'" &
           ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.Email.Trim.ToLower) & "'" &
           ",0,0,'',0,0,'',NULL,0" &
           ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.TipoAlta.ToUpper.Trim) & "'" &
           ",'" & Funciones.pf_ReplaceComillas(InfoConsumidor.IBAN.ToUpper.Trim) & "'" &
           ",'STANDARD'" &
           ", 0,NULL" &
           ",'" & InfoConsumidor.ClaveAPP.Trim & "'" &
           ", " & Funciones.pf_ReplaceTrueFalse(IIf(InfoConsumidor.TipoAlta = "APP", 1, 0)) &
           ",''," & Funciones.ReplacePuntos(InfoConsumidor.IngresosFamiliares) &
            ", " & Funciones.ReplacePuntos(InfoConsumidor.PersonasTrabajan) &
            ",0," & Funciones.pf_ReplaceTrueFalse(InfoConsumidor.Hijo) &
           ", " & InfoConsumidor.ContadorPadre &
           ", " & pf_ReplaceTrueFalse(InfoConsumidor.SoloEstudiosOnLine) &
           ", " & IIf(InfoConsumidor.TipoAlta = "APP" Or InfoConsumidor.TipoAlta = "WEB", "GETDATE()", "NULL") &
           ", " & Funciones.pf_ReplaceTrueFalse(IIf(InfoConsumidor.TipoAlta = "APP", 1, 0)) &
           ", " & TxtFechaAceptaPoliticaPrivacidad &
           ", " & TxtFechaAceptaUsuDatosEncuestas &
           ", " & pf_ReplaceTrueFalse(InfoConsumidor.Online) &
           ", " & pf_ReplaceTrueFalse(InfoConsumidor.Domicilio) &
           ", " & pf_ReplaceTrueFalse(InfoConsumidor.Presencial) &
            ",'' " &
            ")"
            bd.Execute(Sel)

            Res.Codigo = InfoConsumidor.Contador
            Res.Mensaje = ""

        Catch ex As Exception

            Res.Codigo = -1
            Res.Mensaje = ex.Message

            Return Res
        End Try


        If InfoConsumidor.Hijo Then
            EnviarEmailBienvenida = False
        End If

        Try

            If EnviarEmailBienvenida Then
                Dim Asunto As String = "Bienvenido/a a ainia Consumer"
                Dim Texto As String = ""
                Dim TextoSiNoEs As String

                Asunto = "Bienvenido/a a ainia Consumer"
                Texto = ""
                Texto = vbCrLf & "Bienvenido/a a ainia Consumer, ya eres uno de los nuestros!!!" & vbCrLf & vbCrLf & "Te recordamos tus datos de acceso:" & vbCrLf & vbCrLf & "Usuario: " & InfoConsumidor.Email & vbCrLf & "Contraseña: " & Encriptacion.DesEncriptar(InfoConsumidor.ClaveAPP, "LAMBDAPI")

                TextoSiNoEs = vbCrLf & vbCrLf & "Atentamente, " & vbCrLf & vbCrLf & "El equipo de ainia Consumer" & vbCrLf & "consumidores@ainia.es"
                Texto = Texto & vbCrLf & vbCrLf & TextoSiNoEs

                If EnviarCorreoConCuentaConfiguradaConImagen("", InfoConsumidor.Email, , Asunto, Texto) Then

                Else
                    Texto = "Error enviar email bienvenida " & InfoConsumidor.Nombre & vbCrLf & "Mensaje desde la web"

                    EnviarCorreoConCuentaConfigurada("", GL_EmailIncidencias, "", "Error en la web", Texto, "")
                End If
            End If


        Catch ex As Exception

        End Try

        Return Res
    End Function
    Public Function AltaDispositivo(ByVal DatosDispositivo As clDatosDispositivo) As clResultado Implements IwsAConsumer.AltaDispositivo


        Dim clResul As New clResultado
        Dim sel As String = String.Empty

        Dim bd As BaseDatos

        Try
            Configurar()
            bd = New BaseDatos

            Dim IdUsuarioAccede As Integer
            IdUsuarioAccede = ObtenerIdUsuario()

            sel = "INSERT INTO DipositivosConAConsumerEliminados (Contador,ContadorConsumidor,RegistrationID,FechaAlta,VersionAPP,PlayerIdOneSignal,VersionSO,Plataforma,FechaEliminacion,Motivo )   " &
         " SELECT Contador,ContadorConsumidor,RegistrationID,FechaAlta,VersionAPP,PlayerIdOneSignal,VersionSO,Plataforma, GETDATE(),'ALTA DISPOSITIVO' FROM DipositivosConAConsumer WHERE ContadorConsumidor =  " & IdUsuarioAccede
            bd.Execute(sel, , , False)

            sel = "INSERT INTO DipositivosConAConsumerEliminados (Contador,ContadorConsumidor,RegistrationID,FechaAlta,VersionAPP,PlayerIdOneSignal,VersionSO,Plataforma,FechaEliminacion,Motivo )   " &
         " SELECT Contador,ContadorConsumidor,RegistrationID,FechaAlta,VersionAPP,PlayerIdOneSignal,VersionSO,Plataforma, GETDATE(),'ALTA DISPOSITIVO' FROM DipositivosConAConsumer WHERE RegistrationID = '" & DatosDispositivo.RegistrationID & "' AND ContadorConsumidor <>  " & IdUsuarioAccede
            bd.Execute(sel, , , False)



            'sel = "DELETE FROM DipositivosConAConsumer WHERE RegistrationID =  '" & pf_ReplaceComillas(DatosDispositivo.RegistrationID) & "'"
            'sel = "DELETE FROM DipositivosConAConsumer WHERE ContadorConsumidor =  " & IdUsuarioAccede


            'sel = "DELETE FROM DipositivosConAConsumer WHERE RegistrationID =  '" & pf_ReplaceComillas(DatosDispositivo.RegistrationID) & "' OR  ContadorConsumidor =  " & IdUsuarioAccede
            sel = "DELETE FROM DipositivosConAConsumer WHERE ContadorConsumidor =  " & IdUsuarioAccede
            bd.Execute(sel,,, False)

            sel = "DELETE FROM DipositivosConAConsumer WHERE RegistrationID = '" & DatosDispositivo.RegistrationID & "' AND ContadorConsumidor <>  " & IdUsuarioAccede
            bd.Execute(sel,,, False)

            If IsNothing(DatosDispositivo.VersionSO) Then
                DatosDispositivo.VersionSO = ""
            End If


            sel = "INSERT INTO DipositivosConAConsumer (ContadorConsumidor,RegistrationID,FechaAlta,VersionAPP,PlayerIdOneSignal,VersionSO,Plataforma)  VALUES ( " &
                IdUsuarioAccede &
                ", '" & pf_ReplaceComillas(DatosDispositivo.RegistrationID) & "'" &
                ", GETDATE() " &
                ", '" & pf_ReplaceComillas(DatosDispositivo.VersionAPP) & "'" &
                ", '" & pf_ReplaceComillas(DatosDispositivo.PlayerIdOneSignal) & "'" &
                ", '" & pf_ReplaceComillas(DatosDispositivo.VersionSO) & "'" &
                ", '" & pf_ReplaceComillas(DatosDispositivo.Plataforma) & "'" &
                ")"
            bd.Execute(sel,,, False)

            sel = "UPDATE Consumidores SET APPActiva = 1, APPAConsumerActiva =1 WHERE Contador = " & IdUsuarioAccede
            bd.Execute(sel,,, False)

            sel = "UPDATE Consumidores SET FechaAltaAPPAConsumer = GETDATE() WHERE Contador = " & IdUsuarioAccede & " AND FechaAltaAPPAConsumer IS NULL"
            bd.Execute(sel,,, False)

            bd.CerrarBD()


            clResul.Codigo = 0


            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try





    End Function

    Public Function ValidarDispositivo(ByVal DatosDispositivo As clDatosDispositivo) As clResultado Implements IwsAConsumer.ValidarDispositivo


        Dim clResul As New clResultado
        Dim sel As String = String.Empty

        Dim bd As BaseDatos
        Dim Cuantos As Integer

        Try
            Configurar()
            bd = New BaseDatos

            Dim IdUsuarioAccede As Integer
            IdUsuarioAccede = ObtenerIdUsuario()



            sel = "SELECT COUNT(*) FROM DipositivosConAConsumer WHERE RegistrationID =  '" & pf_ReplaceComillas(DatosDispositivo.RegistrationID) & "' OR  ContadorConsumidor =  " & IdUsuarioAccede
            Cuantos = bd.Execute(sel, False, 0, False)

            If Cuantos = 0 Then
                clResul.Codigo = -1
                clResul.Mensaje = ""
            Else
                If Not IsNothing(DatosDispositivo.Plataforma) Then
                    sel = "UPDATE DipositivosConAConsumer SET Plataforma = '" & pf_ReplaceComillas(DatosDispositivo.Plataforma) & "'  WHERE RegistrationID =  '" & pf_ReplaceComillas(DatosDispositivo.RegistrationID) & "' OR  ContadorConsumidor =  " & IdUsuarioAccede
                    bd.Execute(sel, , , False)
                End If
                clResul.Codigo = 0
                clResul.Mensaje = ""
            End If

            bd.CerrarBD()


            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try





    End Function
    Public Function CerrarSesion(ByVal RegistrationID As String) As clResultado Implements IwsAConsumer.CerrarSesion


        Dim clResul As New clResultado
        Dim sel As String = String.Empty

        Dim bd As BaseDatos

        Try
            Configurar()
            bd = New BaseDatos

            Dim IdUsuarioAccede As Integer
            IdUsuarioAccede = ObtenerIdUsuario()

            sel = "INSERT INTO DipositivosConAConsumerEliminados (Contador,ContadorConsumidor,RegistrationID,FechaAlta,VersionAPP,PlayerIdOneSignal,VersionSO,Plataforma,FechaEliminacion,Motivo )   " &
         " SELECT Contador,ContadorConsumidor,RegistrationID,FechaAlta,VersionAPP,PlayerIdOneSignal,VersionSO,Plataforma, GETDATE(),'CIERRE SESION' FROM DipositivosConAConsumer WHERE ContadorConsumidor =  " & IdUsuarioAccede
            bd.Execute(sel, , , False)

            sel = "INSERT INTO DipositivosConAConsumerEliminados (Contador,ContadorConsumidor,RegistrationID,FechaAlta,VersionAPP,PlayerIdOneSignal,VersionSO,Plataforma,FechaEliminacion,Motivo )   " &
         " SELECT Contador,ContadorConsumidor,RegistrationID,FechaAlta,VersionAPP,PlayerIdOneSignal,VersionSO,Plataforma, GETDATE(),'CIERRE SESION' FROM DipositivosConAConsumer WHERE RegistrationID = '" & RegistrationID & "' AND ContadorConsumidor <>  " & IdUsuarioAccede
            bd.Execute(sel, , , False)

            sel = "DELETE FROM DipositivosConAConsumer WHERE ContadorConsumidor =  " & IdUsuarioAccede
            bd.Execute(sel,,, False)

            sel = "DELETE FROM DipositivosConAConsumer WHERE RegistrationID = '" & RegistrationID & "' AND ContadorConsumidor <>  " & IdUsuarioAccede
            bd.Execute(sel,,, False)


            sel = "UPDATE Consumidores SET APPAConsumerActiva =0 WHERE Contador = " & IdUsuarioAccede
            bd.Execute(sel,,, False)

            bd.CerrarBD()


            clResul.Codigo = 0


            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try





    End Function



    Public Function ObtenerEstadoBaja() As clResultado Implements IwsAConsumer.ObtenerEstadoBaja


        Dim clResul As New clResultado
        Dim sel As String = String.Empty

        Dim bd As BaseDatos

        Try
            Configurar()
            bd = New BaseDatos

            Dim blnEstado As Boolean = False
            Dim strEstado As String = ""

            Dim IdUsuarioAccede As Integer
            IdUsuarioAccede = ObtenerIdUsuario()

            sel = "SELECT Baja FROM Consumidores WHERE Contador =  " & IdUsuarioAccede
            blnEstado = bd.Execute(sel, False, False, False)

            If blnEstado Then
                strEstado = "Baja"
            Else
                sel = "SELECT Baja FROM Consumidores WHERE Contador =  " & IdUsuarioAccede
                blnEstado = bd.Execute(sel, False, False, False)
                If blnEstado Then
                    strEstado = "B. Temporal"
                End If
            End If

            clResul.Codigo = 0
            clResul.Mensaje = strEstado

            bd.CerrarBD()


            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try





    End Function

#End Region


#Region "Estudios"

    Public Function ObtenerMensajeEstudio(ByVal ContadorEstudio As Integer) As clResultado Implements IwsAConsumer.ObtenerMensajeEstudio

        Dim clResul As New clResultado


        Try
            Configurar()


            Dim Mensaje As String = PrepararTexto(ContadorEstudio)

            'Dim Mensaje As String = "Soy un texto de pruebas"

            clResul.Codigo = 0
            clResul.Mensaje = Mensaje

            Return clResul

        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function
    Public Function ObtenerEstudios(Tipo As Integer) As List(Of clEstudios) Implements IwsAConsumer.ObtenerEstudios

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        Dim IdUsuarioAccede As Integer

        Try

            IdUsuarioAccede = ObtenerIdUsuario()
            bd = New BaseDatos

            Dim Datos = New List(Of clEstudios)

            '            sel = "EXEC sp_ObtenerEstudios " & IdUsuarioAccede & ", " & Tipo

            Dim FiltroEstudiosPendientes As String = ""
            Dim FiltroEstudiosPasados As String = ""

            FiltroEstudiosPendientes = "  AND CEE.EstudioVisible = 1 AND PublicadoParaAConsumer = 1 AND FechaFinPublicacion is NULL " &
                " AND (( (SELECT COUNT(*) FROM Sesiones S WHERE E.Contador = S.ContadorEstudio AND S.Fecha + ' ' + S.Hora  >= GETDATE() ) > 0 and (SELECT COUNT(*) FROM Sesiones S WHERE E.Contador = S.ContadorEstudio AND S.Numero = CEE.Sesion AND S.Fecha + ' ' + S.Hora  < GETDATE() ) = 0) OR Clasificacion = 'ON LINE' )"

            If Tipo = 1 Then 'Histórico
                FiltroEstudiosPendientes = ""
                'FiltroEstudiosPasados = " AND PublicadoParaAConsumer = 1 AND (FechaFinPublicacion is NOT NULL OR (FechaFinPublicacion IS NULL AND ( (SELECT COUNT(*) FROM Sesiones S WHERE E.Contador = S.ContadorEstudio AND S.Numero = CEE.Sesion AND S.Fecha + ' ' + S.Hora  < GETDATE() ) > 0)   ) OR (FechaFinPublicacion IS NULL AND Sesion =-1))"
                'Para que salgan los viejos también
                FiltroEstudiosPasados = " AND (FechaFinPublicacion is NOT NULL OR (FechaFinPublicacion IS NULL AND ( (SELECT COUNT(*) FROM Sesiones S WHERE E.Contador = S.ContadorEstudio AND S.Numero = CEE.Sesion AND S.Fecha + ' ' + S.Hora  < GETDATE() ) > 0)   ) OR (FechaFinPublicacion IS NULL AND Sesion =-1))"
            End If

            Dim SelInicial As String
            'consumidorestudioestado

            SelInicial = "  SELECT (SELECT MIN (S.Fecha + ' ' + S.Hora) FROM Sesiones S WHERE E.Contador = S.ContadorEstudio     ) as MinFecha, CEE.ContadorConsumidor, E.Clasificacion, CEE.ContadorEstudio,E.Remuneracion, E.Minutos, E.Ciudad , ISNULL (Direccion,'') AS Direccion" &
                 " , CASE WHEN (SELECT ContadorPadre FROM Consumidores C WHERE C.Contador = CEE.ContadorConsumidor) = 0 THEN '' ELSE RTRIM((SELECT Nombre + ' ' + Apellido1 + ' ' + Apellido2 FROM Consumidores C WHERE C.Contador = CEE.ContadorConsumidor)) END AS NombreHijo" &
                 " ,  (SELECT Sexo FROM Consumidores C WHERE C.Contador = CEE.ContadorConsumidor) as Sexo " &
                 " ,  CONVERT (BIT,   CASE WHEN (SELECT CuentaBancaria FROM Consumidores C WHERE C.Contador = CEE.ContadorConsumidor) = '' THEN 0 ELSE 1 END) as IBAN  " &
                 "  ,(SELECT  Telefono FROM CiudadesEstudio C WHERE C.CiudadesEstudio = E.Ciudad) as Telefono" &
                 "  , CASE " &
                 "	WHEN Sesion = 0 THEN 'Pendiente Inscripción'" &
                 "	WHEN Sesion = -1 THEN 'Inscripción cancelada por el usuario'" &
                 "  ELSE ISNULL ('Inscrito para el día ' + (SELECT TOP 1 convert (varchar(50),fecha,103) + ' a las ' + convert (varchar(50),hora) FROM sesiones ws WHERE ws.ContadorEstudio = E.Contador AND ws.Numero = CEE.Sesion),'Error no se encuentra la sesión ' + convert (varchar(50),Sesion)) END as Inscripcion" &
                 "   ,CASE " &
                 "    WHEN Sesion = 0 THEN 'NO INSCRITO'" &
                 "	WHEN Sesion = -1 THEN 'NO ASISTENCIA'" &
                 "	WHEN Sesion = -2 THEN 'NO ASISTENCIA'" &
                 "	ELSE 'INSCRITO' END as Estado" &
                 " , 'Estudio en ' + Ciudad as TituloEstudio" &
                 " ,''  as Enlace" &
                 " , CASE WHEN Cerrado = 0 THEN 'NO' ELSE 'SI' END AS Cerrado " &
                 " , (SELECT TOP 1 Fecha FROM sesiones ws WHERE ws.ContadorEstudio = E.Contador AND ws.Numero = CEE.Sesion) AS Fecha " &
                 " , (SELECT TOP 1 Hora FROM sesiones ws WHERE ws.ContadorEstudio = E.Contador AND ws.Numero = CEE.Sesion) AS Hora " &
                 ", CONVERT (BIT, CASE WHEN Estado = 'ACEPTADO' THEN 1 ELSE 0 END) As  EstudioRealizado" &
                 ", CONVERT (BIT, CASE WHEN Estado = 'NO ASISTIRÉ' THEN 1 ELSE 0 END) As  Cancelacion" &
                 ", CONVERT (BIT, CASE WHEN Estado = 'NO ASISTENCIA' THEN 1 ELSE 0 END) As  Falta" &
                 ",Longitud ,  Latitud" &
                 ", CASE WHEN DATEDIFF (MINUTE, GETDATE(), (SELECT S.Fecha + ' ' + S.Hora FROM Sesiones S WHERE E.Contador = S.ContadorEstudio AND S.Numero = CEE.Sesion   )) < 30 THEN 'SI' ELSE 'NO' END AS CerradoPorTiempo " &
                 ", ISNULL((SELECT Enlace FROM ComunidadOnLineConsumidores ws WHERE ws.ContadorEstudio = E.Contador AND ws.ContadorConsumidor = " & IdUsuarioAccede & " ),'') as ComunidadOnLine " &
                 ", (SELECT MAX(FechaInserta) FROM ConsumidorEstudioEstado WHERE ContadorEstudio = E.Contador) as UltimaInscripcion " &
                 "   FROM XXXXXXXXXXX CEE INNER JOIN estudios E" &
                 "   ON CEE.ContadorEstudio = E.Contador" &
                 "   WHERE (ContadorConsumidor = " & IdUsuarioAccede & " OR (SELECT ContadorPadre FROM Consumidores C WHERE C.Contador = CEE.ContadorConsumidor) = " & IdUsuarioAccede & ")" &
                 "   AND FechaPublicacion IS NOT NULL " & FiltroEstudiosPendientes & FiltroEstudiosPasados &
                 "  AND E.Ciudad <> ''  "

            sel = Replace(SelInicial, "XXXXXXXXXXX", "consumidorestudioestado") & " UNION ALL " & Replace(SelInicial, "XXXXXXXXXXX", "consumidorestudioestadoHistorico") &
                " ORDER BY MinFecha DESC"
            '    "  ORDER BY (SELECT MIN (S.Fecha + ' ' + S.Hora) FROM Sesiones S WHERE E.Contador = S.ContadorEstudio     ) DESC"
            EscribirEnControl("Sel Estudios: " & sel)
            Dim dtr As SqlDataReader
            dtr = bd.ExecuteReader(sel)

            If dtr.HasRows Then
                While dtr.Read()



                    Dim Dato = New clEstudios

                    If Not IsDBNull(dtr("UltimaInscripcion")) Then
                        Dim MinutosUltimaInscripcion As Integer
                        MinutosUltimaInscripcion = DateDiff(DateInterval.Minute, dtr("UltimaInscripcion"), Now)
                        Dato.TextoUltimaFecha = "Ultima inscripción hace " & MinutosUltimaInscripcion & " minutos"
                        If MinutosUltimaInscripcion > 60 Then
                            MinutosUltimaInscripcion = DateDiff(DateInterval.Hour, dtr("UltimaInscripcion"), Now)
                            Dato.TextoUltimaFecha = "Ultima inscripción hace " & MinutosUltimaInscripcion & " horas"
                        End If
                        If MinutosUltimaInscripcion > 1440 Then
                            MinutosUltimaInscripcion = DateDiff(DateInterval.Day, dtr("UltimaInscripcion"), Now)
                            Dato.TextoUltimaFecha = "Ultima inscripción hace " & MinutosUltimaInscripcion & " días"
                        End If

                        'Dato.TextoUltimaFecha = "Ultima inscripción hace 2 minutos"
                    Else
                        Dato.TextoUltimaFecha = ""
                    End If

                    Dato.ContadorConsumidor = dtr("ContadorConsumidor")
                    Dato.Clasificacion = dtr("Clasificacion")
                    Dato.NombreHijo = dtr("NombreHijo")
                    If Dato.NombreHijo <> "" Then
                        Dato.Hijo = True
                    Else
                        Dato.Hijo = False
                    End If

                    If dtr("Sexo") = "MUJER" Then
                        Dato.Hombre = False
                    Else
                        Dato.Hombre = True
                    End If

                    Dato.Ciudad = dtr("Ciudad")
                    Dato.ContadorEstudio = dtr("ContadorEstudio")
                    Dato.Enlace = dtr("Enlace")
                    Dato.Estado = dtr("Estado")
                    Dato.Inscripcion = dtr("Inscripcion")
                    Dato.TituloEstudio = dtr("TituloEstudio")
                    Dato.Cerrado = dtr("Cerrado")
                    If dtr("CerradoPorTiempo") = "SI" Then
                        Dato.Cerrado = "SI"
                    End If
                    Dato.Direccion = dtr("Direccion")
                    Dato.Telefono = dtr("Telefono")
                    Dato.Remuneracion = dtr("Remuneracion")
                    Dato.Minutos = dtr("Minutos")
                    Dato.EstudioRealizado = dtr("EstudioRealizado")
                    Dato.Cancelacion = dtr("Cancelacion")
                    Dato.Falta = dtr("Falta")
                    If IsDBNull(dtr("Latitud")) Then
                        Dato.Latitud = 0
                    Else
                        Dato.Latitud = dtr("Latitud")
                    End If

                    If IsDBNull(dtr("Longitud")) Then
                        Dato.Longitud = 0
                    Else
                        Dato.Longitud = dtr("Longitud")
                    End If

                    If IsDBNull(dtr("Fecha")) Then
                        If IsDBNull(dtr("MinFecha")) Then
                            Dato.strFechaEstudio = ""
                        Else
                            Dato.strFechaEstudio = Microsoft.VisualBasic.Format(dtr("MinFecha"), "dd/MM/yyyy")
                            Dato.FechaEstudio = CDate(Dato.strFechaEstudio)
                        End If

                    Else
                        If IsDBNull(dtr("Hora")) Then
                            Dato.strFechaEstudio = Microsoft.VisualBasic.Format(dtr("Fecha"), "dd/MM/yyyy")
                            Dato.FechaEstudio = CDate(Dato.strFechaEstudio)
                        Else
                            Dato.strFechaEstudio = Microsoft.VisualBasic.Format(dtr("Fecha"), "dd/MM/yyyy") & " " & Microsoft.VisualBasic.Format(dtr("Hora"), "HH:mm")
                            Dato.FechaEstudio = CDate(Dato.strFechaEstudio)
                            'If DateDiff (DateInterval.Minute)
                        End If
                    End If

                    If Dato.Hijo Then
                        sel = "SELECT CuentaBancaria FROM Consumidores WHERE Contador = (SELECT ContadorPadre FROM Consumidores C WHERE C.Contador = " & Dato.ContadorConsumidor & " )"
                        Dim bdCC As New BaseDatos
                        Dim CC As String = bdCC.Execute(sel, False, "")
                        If CC = "" Then
                            Dato.IBAN = False
                        Else
                            Dato.IBAN = True
                        End If
                    Else
                        Dato.IBAN = dtr("IBAN")
                    End If

                    Dato.ComunidadOnLine = dtr("ComunidadOnLine")


                    'Audios
                    Dato.Audios = New List(Of clAudios)

                    If Tipo <> 1 Then 'Pendientes
                        sel = "SELECT A.Id, A.Titulo, A.DuracionMaxima, A.Posicion " &
                       ", CONVERT (BIT, (SELECT COUNT(*) FROM AudiosConsumidores WHERE IdAudio = A.Id AND IdConsumidor =  " & IdUsuarioAccede & " )) as Enviado " &
                       ", ISNULL( (SELECT Nombre FROM Productos WHERE Id = A.IdProducto),'') as Producto " &
                       " FROM Audios A WHERE IdEstudio = " & dtr("ContadorEstudio")

                        Dim bd2 As New BaseDatos
                        Dim dtr2 As SqlDataReader
                        dtr2 = bd2.ExecuteReader(sel)

                        If dtr2.HasRows Then
                            While dtr2.Read()

                                Dim Audio = New clAudios
                                Audio.DuracionMaxima = dtr2("DuracionMaxima")
                                Audio.Enviado = dtr2("Enviado")
                                Audio.Id = dtr2("Id")
                                Audio.Titulo = dtr2("Titulo")
                                Audio.Posicion = dtr2("Posicion")
                                Audio.Producto = dtr2("Producto")
                                Audio.Texto = ""

                                Dato.Audios.Add(Audio)
                            End While
                        End If
                        dtr2.Close()
                    End If

                    'FIN Audios

                    Datos.Add(Dato)


                    'If Not IsDBNull(dtr("FechaDeNacimiento")) Then
                    '    Dato.FechaDeNacimiento = dtr("FechaDeNacimiento")
                    '    Dato.AnoDeNacimiento = Year(dtr("FechaDeNacimiento"))
                    '    Dato.MesDeNacimiento = Month(dtr("FechaDeNacimiento"))
                    '    Dato.DiaDeNacimiento = Day(dtr("FechaDeNacimiento"))
                    'Else
                    '    Dato.AnoDeNacimiento = 0
                    '    Dato.MesDeNacimiento = 0
                    '    Dato.DiaDeNacimiento = 0
                    'End If

                End While

            End If


            dtr.Close()



            Return Datos



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try



    End Function
    Public Function PonerEnReserva(ContadorEstudio As Integer, Sesion As Integer) As clResultado Implements IwsAConsumer.PonerEnReserva


        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        Dim IdUsuarioAccede As Integer

        Try

            IdUsuarioAccede = ObtenerIdUsuario()
            bd = New BaseDatos

            sel = "SELECT COUNT(*) FROM ReservasEstudios WHERE ContadorEstudio = " & ContadorEstudio & " AND ContadorConsumidor = " & IdUsuarioAccede & " AND Sesion = " & Sesion
            Dim Cuantos As Boolean = bd.Execute(sel, False, 0)
            If Cuantos = 0 Then
                sel = "INSERT INTO ReservasEstudios (ContadorEstudio,ContadorConsumidor,Sesion ) VALUES (" & ContadorEstudio & ", " & IdUsuarioAccede & ", " & Sesion & ")"
                bd.Execute(sel)
            Else
                sel = "DELETE FROM ReservasEstudios WHERE ContadorEstudio = " & ContadorEstudio & " AND ContadorConsumidor = " & IdUsuarioAccede & " AND Sesion=" & Sesion
                bd.Execute(sel)
            End If



            clResul.Codigo = 0
            clResul.Mensaje = ""
            clResul.InformacionAdicional = ""




            Return clResul



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try





    End Function
    Public Function ObtenerEstudioDetalle(ContadorEstudio As Integer, ContadorConsumidor As Integer) As List(Of clEstudioDetalle) Implements IwsAConsumer.ObtenerEstudioDetalle

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        'Dim IdUsuarioAccede As Integer


        '  ContadorConsumidor = 53731

        Try

            '  IdUsuarioAccede = ObtenerIdUsuario()
            bd = New BaseDatos

            Dim EstudiosDetalle As New List(Of clEstudioDetalle)

            Dim Edad As Integer
            Dim Sexo As String = ""

            sel = "SELECT Edad, Sexo  FROM ConsumidorEstudioEstado WHERE ContadorEstudio = " & ContadorEstudio & "  AND ContadorConsumidor = " & ContadorConsumidor


            Dim dreRango As SqlDataReader
            dreRango = bd.ExecuteReader(sel)
            If dreRango.HasRows Then
                While dreRango.Read
                    Edad = dreRango("Edad")
                    Sexo = dreRango("Sexo")
                End While
            Else
                dreRango.Close()
                Return EstudiosDetalle
            End If
            dreRango.Close()


            Dim CampoABuscar As String
            If Sexo.ToString.ToUpper = "HOMBRE" Then
                CampoABuscar = "DisponibleHombres"
            Else
                CampoABuscar = "DisponibleMujeres"
            End If

            Dim CampoDisponible As String
            '    Sel = "SELECT " & CampoABuscar & " FROM webrangosedad WHERE EdadInicial <= " & Edad & " AND EdadFinal >= " & Edad & " AND ContadorEstudio = " & ContadorEstudio

            If clGenerales.Cuenta("Estudios", " WHERE Contador = " & ContadorEstudio & " AND FechaFinPublicacion IS NULL") = 0 Then
                CampoDisponible = "0"
            Else
                Dim Cuotas As Boolean = LlevaCuotas(ContadorEstudio)

                If Cuotas Then
                    sel = "SELECT CantidadFinal - Reclutados as Disponible FROM EstudiosCuotasTablaFinal WHERE Id = (SELECT IdTablaFinal FROM EstudiosCuotasConsumidoresTablaFinal WHERE IdEstudio = " & ContadorEstudio & " AND ContadorConsumidor = " & ContadorConsumidor & ") "

                Else
                    sel = "SELECT " & CampoABuscar & " FROM (" &
                                                                           " SELECT  Contador, EdadInicial, EdadFinal, " &
                                                                          " Hombres -(SELECT COUNT(*) FROM ConsumidorEstudioEstado CEE " &
                                                                          " WHERE CEE.ContadorConsumidor <> " & ContadorConsumidor & " AND CEE.ContadorEstudio = R.ContadorEstudio AND CEE.Sexo = 'HOMBRE'  AND Estado = 'ACEPTADO' AND CEE.Edad  >= R.EdadInicial " &
                                                                          " AND CEE.Edad  <= R.EdadFinal) AS DisponibleHombres, " &
                                                                          " Mujeres - (SELECT COUNT(*) FROM ConsumidorEstudioEstado CEE " &
                                                                          " WHERE CEE.ContadorConsumidor <> " & ContadorConsumidor & " AND CEE.ContadorEstudio = R.ContadorEstudio AND CEE.Sexo = 'MUJER' AND Estado = 'ACEPTADO' AND CEE.Edad  >= R.EdadInicial  AND" &
                                                                          " CEE.Edad  <= R.EdadFinal) AS DisponibleMujeres " &
                                                                          "  FROM RangosEdad R WHERE ContadorEstudio = " & ContadorEstudio & ") s" &
                                                                          " WHERE EdadInicial <= " & Edad & " AND EdadFinal >= " & Edad




                End If

                If bd.Execute(sel, False) > 0 Then
                    CampoDisponible = "Disponible"
                Else
                    CampoDisponible = "0"
                End If
            End If

            EscribirEnControl("SEL Estudio Detalla 1 " & sel)

            sel = "SELECT Sesion from ConsumidorEstudioEstado CEE WHERE CEE.ContadorConsumidor = " & ContadorConsumidor & " AND CEE.ContadorEstudio = " & ContadorEstudio & " and Estado = 'ACEPTADO'"
            Dim SesionInscrito As Integer = -2
            SesionInscrito = bd.Execute(sel, False, -2, False)

            'sel = "SELECT CONVERT(VARCHAR(50)," & ContadorEstudio & ") + '|' + CONVERT(VARCHAR(50)," & ContadorConsumidor & ") + '|' + CONVERT(VARCHAR(50),Numero) + '|' + CONVERT(VARCHAR(50),CASE WHEN " & CampoDisponible & " = 0 THEN 0 ELSE Disponible END) AS Clave , Numero AS Sesiones,  Fecha,  Hora, CASE WHEN " & CampoDisponible & " = 0 THEN 0 ELSE " & CampoDisponible & " END  as Disponible," & ContadorEstudio & " AS ContadorEstudio FROM " &
            '      " (SELECT ContadorEstudio,Numero,Fecha,Hora,NumeroDeConsumidores " &
            '      ", NumeroDeConsumidores - ( select COUNT (*) FROM ConsumidorEstudioEstado CEE WHERE CEE.ContadorConsumidor <> " & ContadorConsumidor & " AND CEE.ContadorEstudio = S.ContadorEstudio AND CEE.Sesion = S.Numero and Estado = 'ACEPTADO' ) as Disponible " &
            '      " FROM Sesiones S WHERE ContadorEstudio = " & ContadorEstudio & ") S" &
            '      " WHERE ContadorEstudio = " & ContadorEstudio &
            '      " UNION ALL  " &
            '      " SELECT  CONVERT(VARCHAR(50)," & ContadorEstudio & ") + '|' + CONVERT(VARCHAR(50)," & ContadorConsumidor & ") + '|-1|1' AS Clave ,  100 AS Sesiones, '20000101' as Fecha,  '' AS Hora, 100  as Disponible," & ContadorEstudio & " AS ContadorEstudio" &
            '      " ORDER BY Numero "

            sel = "SELECT CONVERT(VARCHAR(50)," & ContadorEstudio & ") + '|' + CONVERT(VARCHAR(50)," & ContadorConsumidor & ") + '|' + CONVERT(VARCHAR(50),Numero) + '|' + CONVERT(VARCHAR(50),CASE WHEN " & CampoDisponible & " = 0 THEN 0 ELSE Disponible END) AS Clave , Numero AS Sesiones,  Fecha,  Hora, CASE WHEN " & CampoDisponible & " = 0 THEN 0 ELSE " & CampoDisponible & " END  as Disponible," & ContadorEstudio & " AS ContadorEstudio, EnReserva FROM " &
                  " (SELECT ContadorEstudio,Numero,Fecha,Hora,NumeroDeConsumidores " &
                  ", NumeroDeConsumidores - ( select COUNT (*) FROM ConsumidorEstudioEstado CEE WHERE CEE.ContadorEstudio = S.ContadorEstudio AND CEE.Sesion = S.Numero and Estado = 'ACEPTADO' ) as Disponible " &
                  ", ( SELECT COUNT (*) FROM ReservasEstudios CEE WHERE CEE.ContadorEstudio = S.ContadorEstudio AND CEE.ContadorConsumidor = " & ContadorConsumidor & " AND CEE.Sesion = S.Numero ) as EnReserva " &
                  " FROM Sesiones S WHERE ContadorEstudio = " & ContadorEstudio & ") S" &
                  " WHERE ContadorEstudio = " & ContadorEstudio &
                  " UNION ALL  " &
                  " SELECT  CONVERT(VARCHAR(50)," & ContadorEstudio & ") + '|' + CONVERT(VARCHAR(50)," & ContadorConsumidor & ") + '|-1|1' AS Clave ,  100 AS Sesiones, '20000101' as Fecha,  '' AS Hora, 100  as Disponible," & ContadorEstudio & " AS ContadorEstudio,-1 as EnReserva" &
                  " ORDER BY Numero "

            EscribirEnControl("SEL Estudio Detalla 2 " & sel)

            '   EscribirEnControl("sel det est " & sel)

            Dim dtr As SqlClient.SqlDataReader
            dtr = bd.ExecuteReader(sel)

            If dtr.HasRows Then
                While dtr.Read
                    Dim EstudioDetalle As New clEstudioDetalle

                    EstudioDetalle.ContadorEstudio = dtr("ContadorEstudio")
                    EstudioDetalle.Clave = dtr("Clave")
                    EstudioDetalle.Disponible = dtr("Disponible")
                    If Not IsDBNull(dtr("Fecha")) Then
                        If dtr("Fecha") = #01/01/2000# Then
                            EstudioDetalle.Fecha = "No podré asistir"
                        Else
                            EstudioDetalle.Fecha = Microsoft.VisualBasic.Format(dtr("Fecha"), "dd/MM/yyyy")
                        End If

                    Else
                        EstudioDetalle.Fecha = ""
                    End If
                    If Not IsDBNull(dtr("Hora")) Then
                        If dtr("Fecha") = #01/01/2000# Then
                            EstudioDetalle.Hora = ""
                        Else
                            EstudioDetalle.Hora = Microsoft.VisualBasic.Format(dtr("Hora"), "HH:mm")
                        End If

                    Else
                        EstudioDetalle.Hora = ""
                    End If

                    EstudioDetalle.Sesiones = dtr("Sesiones")
                    EstudioDetalle.InscritoEnEstaSesion = False

                    If SesionInscrito = EstudioDetalle.Sesiones Then
                        EstudioDetalle.InscritoEnEstaSesion = True
                    End If

                    If dtr("EnReserva") > 0 Then
                        EstudioDetalle.EnReserva = True
                    Else
                        EstudioDetalle.EnReserva = False
                    End If


                    EstudiosDetalle.Add(EstudioDetalle)

                End While
            End If


            dtr.Close()



            Return EstudiosDetalle



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try



    End Function
    'Public Function ObtenerEstudioDetalle(ContadorEstudio As Integer) As List(Of clEstudioDetalle) Implements IwsAConsumer.ObtenerEstudioDetalle

    '    Dim clResul As New clResultado
    '    Dim sel As String = String.Empty
    '    Dim bd As BaseDatos
    '    Dim IdUsuarioAccede As Integer

    '    Try

    '        IdUsuarioAccede = ObtenerIdUsuario()
    '        bd = New BaseDatos

    '        Dim EstudiosDetalle As New List(Of clEstudioDetalle)

    '        Dim Edad As Integer
    '        Dim Sexo As String = ""

    '        sel = "SELECT Edad, Sexo  FROM ConsumidorEstudioEstado WHERE ContadorEstudio = " & ContadorEstudio & "  AND ContadorConsumidor = " & IdUsuarioAccede


    '        Dim dreRango As SqlDataReader
    '        dreRango = bd.ExecuteReader(sel)
    '        If dreRango.HasRows Then
    '            While dreRango.Read
    '                Edad = dreRango("Edad")
    '                Sexo = dreRango("Sexo")
    '            End While
    '        Else
    '            dreRango.Close()
    '            Return EstudiosDetalle
    '        End If
    '        dreRango.Close()


    '        Dim CampoABuscar As String
    '        If Sexo.ToString.ToUpper = "HOMBRE" Then
    '            CampoABuscar = "DisponibleHombres"
    '        Else
    '            CampoABuscar = "DisponibleMujeres"
    '        End If

    '        Dim CampoDisponible As String
    '        '    Sel = "SELECT " & CampoABuscar & " FROM webrangosedad WHERE EdadInicial <= " & Edad & " AND EdadFinal >= " & Edad & " AND ContadorEstudio = " & ContadorEstudio

    '        If clGenerales.Cuenta("Estudios", " WHERE Contador = " & ContadorEstudio & " AND FechaFinPublicacion IS NULL") = 0 Then
    '            CampoDisponible = "0"
    '        Else
    '            sel = "SELECT " & CampoABuscar & " FROM (" &
    '                                                                   " SELECT  Contador, EdadInicial, EdadFinal, " &
    '                                                                  " Hombres -(SELECT COUNT(*) FROM ConsumidorEstudioEstado CEE " &
    '                                                                  " WHERE CEE.ContadorConsumidor <> " & IdUsuarioAccede & " AND CEE.ContadorEstudio = R.ContadorEstudio AND CEE.Sexo = 'HOMBRE'  AND Estado = 'ACEPTADO' AND CEE.Edad  >= R.EdadInicial " &
    '                                                                  " AND CEE.Edad  <= R.EdadFinal) AS DisponibleHombres, " &
    '                                                                  " Mujeres - (SELECT COUNT(*) FROM ConsumidorEstudioEstado CEE " &
    '                                                                  " WHERE CEE.ContadorConsumidor <> " & IdUsuarioAccede & " AND CEE.ContadorEstudio = R.ContadorEstudio AND CEE.Sexo = 'MUJER' AND Estado = 'ACEPTADO' AND CEE.Edad  >= R.EdadInicial  AND" &
    '                                                                  " CEE.Edad  <= R.EdadFinal) AS DisponibleMujeres " &
    '                                                                  "  FROM RangosEdad R WHERE ContadorEstudio = " & ContadorEstudio & ") s" &
    '                                                                  " WHERE EdadInicial <= " & Edad & " AND EdadFinal >= " & Edad


    '            If bd.Execute(sel, False) > 0 Then
    '                CampoDisponible = "Disponible"
    '            Else
    '                CampoDisponible = "0"
    '            End If
    '        End If

    '        sel = "SELECT Sesion from ConsumidorEstudioEstado CEE WHERE CEE.ContadorConsumidor = " & IdUsuarioAccede & " AND CEE.ContadorEstudio = " & ContadorEstudio & " and Estado = 'ACEPTADO'"
    '        Dim SesionInscrito As Integer = -2
    '        SesionInscrito = bd.Execute(sel, False, -2, False)

    '        'sel = "SELECT CONVERT(VARCHAR(50)," & ContadorEstudio & ") + '|' + CONVERT(VARCHAR(50)," & IdUsuarioAccede & ") + '|' + CONVERT(VARCHAR(50),Numero) + '|' + CONVERT(VARCHAR(50),CASE WHEN " & CampoDisponible & " = 0 THEN 0 ELSE Disponible END) AS Clave , Numero AS Sesiones,  Fecha,  Hora, CASE WHEN " & CampoDisponible & " = 0 THEN 0 ELSE " & CampoDisponible & " END  as Disponible," & ContadorEstudio & " AS ContadorEstudio FROM " &
    '        '      " (SELECT ContadorEstudio,Numero,Fecha,Hora,NumeroDeConsumidores " &
    '        '      ", NumeroDeConsumidores - ( select COUNT (*) FROM ConsumidorEstudioEstado CEE WHERE CEE.ContadorConsumidor <> " & IdUsuarioAccede & " AND CEE.ContadorEstudio = S.ContadorEstudio AND CEE.Sesion = S.Numero and Estado = 'ACEPTADO' ) as Disponible " &
    '        '      " FROM Sesiones S WHERE ContadorEstudio = " & ContadorEstudio & ") S" &
    '        '      " WHERE ContadorEstudio = " & ContadorEstudio &
    '        '      " UNION ALL  " &
    '        '      " SELECT  CONVERT(VARCHAR(50)," & ContadorEstudio & ") + '|' + CONVERT(VARCHAR(50)," & IdUsuarioAccede & ") + '|-1|1' AS Clave ,  100 AS Sesiones, '20000101' as Fecha,  '' AS Hora, 100  as Disponible," & ContadorEstudio & " AS ContadorEstudio" &
    '        '      " ORDER BY Numero "

    '        sel = "SELECT CONVERT(VARCHAR(50)," & ContadorEstudio & ") + '|' + CONVERT(VARCHAR(50)," & IdUsuarioAccede & ") + '|' + CONVERT(VARCHAR(50),Numero) + '|' + CONVERT(VARCHAR(50),CASE WHEN " & CampoDisponible & " = 0 THEN 0 ELSE Disponible END) AS Clave , Numero AS Sesiones,  Fecha,  Hora, CASE WHEN " & CampoDisponible & " = 0 THEN 0 ELSE " & CampoDisponible & " END  as Disponible," & ContadorEstudio & " AS ContadorEstudio FROM " &
    '              " (SELECT ContadorEstudio,Numero,Fecha,Hora,NumeroDeConsumidores " &
    '              ", NumeroDeConsumidores - ( select COUNT (*) FROM ConsumidorEstudioEstado CEE WHERE CEE.ContadorEstudio = S.ContadorEstudio AND CEE.Sesion = S.Numero and Estado = 'ACEPTADO' ) as Disponible " &
    '              " FROM Sesiones S WHERE ContadorEstudio = " & ContadorEstudio & ") S" &
    '              " WHERE ContadorEstudio = " & ContadorEstudio &
    '              " UNION ALL  " &
    '              " SELECT  CONVERT(VARCHAR(50)," & ContadorEstudio & ") + '|' + CONVERT(VARCHAR(50)," & IdUsuarioAccede & ") + '|-1|1' AS Clave ,  100 AS Sesiones, '20000101' as Fecha,  '' AS Hora, 100  as Disponible," & ContadorEstudio & " AS ContadorEstudio" &
    '              " ORDER BY Numero "

    '        '   EscribirEnControl("sel det est " & sel)

    '        Dim dtr As SqlClient.SqlDataReader
    '        dtr = bd.ExecuteReader(sel)

    '        If dtr.HasRows Then
    '            While dtr.Read
    '                Dim EstudioDetalle As New clEstudioDetalle

    '                EstudioDetalle.ContadorEstudio = dtr("ContadorEstudio")
    '                EstudioDetalle.Clave = dtr("Clave")
    '                EstudioDetalle.Disponible = dtr("Disponible")
    '                If Not IsDBNull(dtr("Fecha")) Then
    '                    If dtr("Fecha") = #01/01/2000# Then
    '                        EstudioDetalle.Fecha = "No podré asistir"
    '                    Else
    '                        EstudioDetalle.Fecha = Microsoft.VisualBasic.Format(dtr("Fecha"), "dd/MM/yyyy")
    '                    End If

    '                Else
    '                    EstudioDetalle.Fecha = ""
    '                End If
    '                If Not IsDBNull(dtr("Hora")) Then
    '                    If dtr("Fecha") = #01/01/2000# Then
    '                        EstudioDetalle.Hora = ""
    '                    Else
    '                        EstudioDetalle.Hora = Microsoft.VisualBasic.Format(dtr("Hora"), "HH:mm")
    '                    End If

    '                Else
    '                    EstudioDetalle.Hora = ""
    '                End If

    '                EstudioDetalle.Sesiones = dtr("Sesiones")
    '                EstudioDetalle.InscritoEnEstaSesion = False

    '                If SesionInscrito = EstudioDetalle.Sesiones Then
    '                    EstudioDetalle.InscritoEnEstaSesion = True
    '                End If

    '                EstudiosDetalle.Add(EstudioDetalle)

    '            End While
    '        End If


    '        dtr.Close()



    '        Return EstudiosDetalle



    '    Catch ex As Exception

    '        Dim NombreFuncion As String = ObtenerNombreFuncion()

    '        EscribirEnControl("Error " & NombreFuncion & ": " & sel)

    '        clResul.Codigo = GL_CodigoErrorGeneral
    '        clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

    '        EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

    '        Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
    '        Throw fe

    '    End Try



    'End Function
    Function ActualizarInscripcionAEstudio(Clave As String, TipoInscripcion As String) As clResultado Implements IwsAConsumer.ActualizarInscripcionAEstudio

        Dim clResul As New clResultado

        clResul.Codigo = 0
        clResul.Mensaje = ""

        If String.IsNullOrEmpty(Clave) Then
            Dim MiError As New clMensajesDeError
            clResul = MiError.ErroFaltaParametro
            Dim fe As FaultException(Of clResultado) = New FaultException(Of clResultado)(clResul, New FaultReason(clResul.Mensaje))
            Throw fe
        End If
        Clave.ToString()
        Dim sel As String = String.Empty
        Dim bd As BaseDatos

        'Dim IdUsuarioAccede As Integer
        Try

            'IdUsuarioAccede = ObtenerIdUsuario()
            Funciones.Configurar()
            bd = New BaseDatos

            If IsNothing(TipoInscripcion) Then
                TipoInscripcion = ""
            End If

            Dim ContadorEstudio As Integer
            Dim ContadorConsumidor As Integer
            Dim Sesion As Integer
            Dim Disponible As Integer
            Dim Edad As Integer = 0
            Dim Sexo As String = ""
            Dim NombreConsmidor As String = ""
            Dim ContaPadre As Integer

            Dim ClaveLista() As String


            ClaveLista = Split(Clave, "|")
            ContadorEstudio = ClaveLista(0)
            ContadorConsumidor = ClaveLista(1)
            Sesion = ClaveLista(2)
            Disponible = ClaveLista(3)


            Dim dtr As SqlClient.SqlDataReader
            sel = "SELECT ContadorPadre, Nombre FROM Consumidores WHERE Contador = " & ContadorConsumidor
            dtr = bd.ExecuteReader(sel)

            If dtr.HasRows Then
                dtr.Read()
                NombreConsmidor = dtr("Nombre")
                ContaPadre = dtr("ContadorPadre")

            End If
            dtr.Close()

            Dim ContaParaBanco As Integer
            Dim Cuenta As String = ""
            If ContaPadre <> 0 Then
                ContaParaBanco = ContaPadre
            Else
                ContaParaBanco = ContadorConsumidor
            End If
            sel = "SELECT CuentaBancaria FROM Consumidores WHERE Contador = " & ContaParaBanco
            Cuenta = bd.Execute(sel, False, "", False).ToString.Trim

            If Cuenta = "" Then
                bd.CerrarBD()
                clResul.Codigo = -1
                clResul.Mensaje = "Para poder inscribirte a un estudio es necesario que tengamos tu IBAN para poder remunerarte"
                Return clResul
            End If

            If Sesion = 0 Then
                sel = "SELECT Clasificacion FROM Estudios WHERE Contador = " & ContadorEstudio
                Dim Clasificacion = bd.Execute(sel, False, "", False)
                If Clasificacion = "ON LINE" Then
                    sel = "SELECT TOP 1 Numero FROM Sesiones WHERE ContadorEstudio = " & ContadorEstudio
                    Sesion = bd.Execute(sel, False, 1, False)
                End If

            End If


            '****************
            sel = "SELECT Edad,Sexo FROM ConsumidorEstudioEstado WHERE ContadorEstudio = " & ContadorEstudio & " AND ContadorConsumidor = " & ContadorConsumidor
            dtr = bd.ExecuteReader(sel)

            If dtr.HasRows Then
                dtr.Read()
                Sexo = dtr("Sexo")
                Edad = dtr("Edad")

            End If
            dtr.Close()
            Dim DisponibleSesion As Integer = 100

            Dim Cuotas As Boolean
            sel = "SELECT Cuotas FROM Estudios WHERE Contador = " & ContadorEstudio
            Cuotas = bd.Execute(sel, False, , False)

            If clGenerales.Cuenta("Estudios", " WHERE Contador = " & ContadorEstudio & " AND  FechaFinPublicacion IS NULL ") = 0 Then
                clResul.Codigo = -2
                clResul.Mensaje = "El estudio ya no está disponible cerrado"
                Return clResul
            Else

                If Sesion <> -1 Then
                    If clGenerales.Cuenta("Estudios", " WHERE Contador = " & ContadorEstudio & " AND  Cerrado = 1") > 0 Then
                        clResul.Codigo = -2
                        clResul.Mensaje = "El estudio ya está cerrado"
                        Return clResul
                    Else
                        If ObtenerDisponibleSesion(Edad, Sexo, ContadorEstudio, Sesion, ContadorConsumidor, Cuotas) <= 0 Then
                            clResul.Codigo = -1
                            clResul.Mensaje = "La sesión seleccionada se encuentra completa"
                            Return clResul
                        End If
                    End If
                End If
            End If



            If Sesion > 0 Then

                Dim aff As Integer
                sel = "UPDATE ConsumidorEstudioEstado SET Estado = 'ACEPTADO', Sesion=" & Sesion & ", Observaciones = '', Edad = " & Edad & ",SMS=NULL,PagadoPorTransferencia='',FechaPagoTransferencia=NULL ,TipoInscripcion = '" & TipoInscripcion & "', FechaInscripcion = GETDATE(),Sexo= '" & Sexo & "', FechaInserta = GETDATE() WHERE ContadorEstudio = " & ContadorEstudio & " AND ContadorConsumidor = " & ContadorConsumidor
                aff = bd.Execute(sel, , , False)
                If aff < 1 Then
                    sel = "INSERT INTO ConsumidorEstudioEstado(ContadorEstudio,ContadorConsumidor,Estado,Sesion,Observaciones,Edad,SMS,PagadoPorTransferencia,FechaPagoTransferencia,TipoInscripcion,FechaInscripcion,Sexo,FechaInserta) VALUES (" & ContadorEstudio & ", " & ContadorConsumidor & ",  'ACEPTADO'," & Sesion & ",''," & Edad & ",NULL,0,NULL,'" & TipoInscripcion & "',GETDATE(), '" & Sexo & "',GETDATE())"
                    bd.Execute(sel, , , False)
                End If


                If Cuotas Then
                    sel = "SELECT IdTablaFinal FROM EstudiosCuotasConsumidoresTablaFinal WHERE IdEstudio = " & ContadorEstudio & " AND ContadorConsumidor = " & ContadorConsumidor
                    Dim IdTablaFinal As Integer
                    IdTablaFinal = bd.Execute(sel, False, 0, False)
                    sel = "UPDATE EstudiosCuotasTablaFinal SET Reclutados = Reclutados + 1   WHERE Id =  " & IdTablaFinal
                    bd.Execute(sel, , , False)
                End If


                'Dim LlevaCuotas As Boolean
                'sel = "SELECT Cuotas FROM Estudios WHERE Contador = " & ContadorEstudio
                'LlevaCuotas = bd.Execute(sel, False,, False)
                'If LlevaCuotas Then
                '    sel = "UPDATE EstudiosCuotasConsumidoresTablaFinal SET Reclutados = Reclutados + 1   WHERE IdEstudio = " & ContadorEstudio & " AND ContadorConsumidor = " & ContadorConsumidor
                '    bd.Execute(sel, , , False)
                'End If


                '13/7/19
                'Quito esto, ya no creo que sea necesario avisar
                'If TipoInscripcion <> "APP" Then

                '    Dim bd2 As New BaseDatos
                '    Dim dtr2 As SqlDataReader

                '    sel = "SELECT Fecha, Hora FROM Sesiones WHERE contadorEstudio = " & ContadorEstudio & " AND Numero = " & Sesion
                '    dtr2 = bd2.ExecuteReader(sel)

                '    Dim TextoAEnviar As String = ""
                '    If dtr2.HasRows Then
                '        While dtr2.Read
                '            TextoAEnviar = "Te esperamos el próximo " & Microsoft.VisualBasic.Format(CDate(dtr2("Fecha")), "d ' de ' MMMM") & " a las " & Microsoft.VisualBasic.Format(CDate(dtr2("Hora")), "HH:mm") & " h. para participar en un estudio de ainia Consumer. Si no vas a poder asistir comunícalo. Gracias."
                '        End While
                '    End If
                '    bd2.CerrarBD()

                '    sel = "SELECT Direccion FROM Estudios WHERE Contador = " & ContadorEstudio

                '    'Dim Ciudad As String = bd.Execute(sel, False, , False)
                '    Dim Direccion As String = bd.Execute(sel, False, "", False)

                '    Dim ContaABuscar As Integer = ContadorConsumidor

                '    If ContaPadre <> 0 Then
                '        ContaABuscar = ContaPadre

                '    End If


                '    Dim Email As String = bd.Execute("SELECT Email FROM Consumidores WHERE Contador = " & ContaABuscar, False)

                '    '      Dim Email As String = bd.Execute("SELECT Email FROM Consumidores WHERE Contador = " & ContadorConsumidor, False)

                '    'Select Case Ciudad.ToUpper
                '    '    Case "VALENCIA"
                '    '        Direccion = "C/ Benjamín Franklin 5-11 - Paterna - Valencia "

                '    '    Case "MADRID"
                '    '        Direccion = "" ' "C/ General Díaz Porlier 45 local - Madrid "  
                '    'End Select



                '    TextoAEnviar = TextoAEnviar & vbCrLf & Direccion
                '    EnviarCorreoConCuentaConfigurada("", Email, "", "Alta convocatoria on line", TextoAEnviar)

                'End If
                '13/7/19
                'Quito esto, ya no creo que sea necesario avisar

            Else

                Dim SesionAntes As Integer

                sel = "SELECT Sesion FROM ConsumidorEstudioEstado WHERE ContadorEstudio = " & ContadorEstudio & " AND ContadorConsumidor = " & ContadorConsumidor
                SesionAntes = bd.Execute(sel, False, -1, False)

                sel = "UPDATE ConsumidorEstudioEstado SET Estado = 'NO ASISTIRÉ', Sesion=-1, TipoInscripcion = '" & TipoInscripcion & "', FechaInscripcion = GETDATE() WHERE ContadorEstudio = " & ContadorEstudio & " AND ContadorConsumidor = " & ContadorConsumidor
                bd.Execute(sel,,, False)

                If SesionAntes > 0 Then
                    'Mirar si hay que avisar a reservas


                    Dim DisponibleDespuesEliminar As Integer
                    DisponibleDespuesEliminar = ObtenerDisponiblePorSesion(ContadorEstudio, SesionAntes)

                    If DisponibleDespuesEliminar = 1 Then
                        InsertarReservasEnviarAvisosSesion(ContadorEstudio, SesionAntes, Cuotas, "CANCELACION CONSUMIDOR")
                    End If


                    If Cuotas Then
                        sel = "SELECT IdTablaFinal FROM EstudiosCuotasConsumidoresTablaFinal WHERE IdEstudio = " & ContadorEstudio & " AND ContadorConsumidor = " & ContadorConsumidor
                        Dim IdTablaFinal As Integer
                        IdTablaFinal = bd.Execute(sel, False, 0, False)
                        sel = "UPDATE EstudiosCuotasTablaFinal SET Reclutados = Reclutados - 1   WHERE Id   =  " & IdTablaFinal
                        bd.Execute(sel, , , False)
                    End If


                    Dim CodigoSig As String
                    sel = "SELECT CodigoSIG FROM Estudios WHERE Contador = " & ContadorEstudio
                    CodigoSig = bd.Execute(sel, False, "")

                    Dim Asunto As String
                    Asunto = "Asistencia cancelada estudio " & CodigoSig

                    Dim Mensaje As String
                    Mensaje = "El consumidor " & NombreConsmidor & " estaba apuntado para la sesión " & SesionAntes & " del estudio " & CodigoSig & ". Acaba de indicar que no asistirá"



                    EnviarCorreoConCuentaConfigurada("", "catas@ainia.es", "", Asunto, Mensaje, "ainia Consumer")
                End If



                'Sel = "DELETE FROM ConsumidorEstudioEstado WHERE ContadorEstudio = " & ContadorEstudio & " AND ContadorConsumidor = " & ContadorConsumidor
                'bd.Execute(Sel, , , False)

            End If
            'Dim RegistroPendiente As New c_clCEE

            'sel = "SELECT * FROM ConsumidorEstudioEstado WHERE ContadorEstudio = " & ContadorEstudio & " AND ContadorConsumidor = " & ContadorConsumidor

            'dtr = bd.ExecuteReader(sel)

            'If dtr.HasRows Then
            '    dtr.Read()
            '    ContadorConsumidor = dtr("ContadorConsumidor")
            '    ContadorEstudio = dtr("ContadorEstudio")
            '    Edad = dtr("Edad")
            '    Estado = dtr("Estado")
            '    NIF = dtr("NIF")
            '    Nombre = dtr("Nombre")
            '    Sesion = Sesion
            '    Sexo = dtr("Sexo")
            '    TipoInscripcion = "APP"

            '    '  sel = "INSERT INTO SesionesSolicitadas (ContadorCEE, ContadorConsumidor,ContadorEstudio, Sesion, Fecha ) VALUES (" & ContadorCEE & ", " & ContadorConsumidor & ", " & ContadorEstudio & ", " & Sesion & ", GETDATE())"

            'End If
            'dtr.Close()

            'If Sesion <> -1 Then
            '    If ObtenerDisponibleSesion(Edad, Sexo, ContadorEstudio, Sesion, ContadorConsumidor) <= 0 Then
            '        clResul.Codigo = -1
            '        clResul.Mensaje = "La sesión seleccionada se encuentra completa"
            '        bd.CerrarBD()
            '        Return clResul
            '    End If
            'End If



            ' Dim DisponibleSesion As Integer = 100

            '  Res = ActualizarConsumidores(RegistroPendiente)
            'If Res.Codigo < 0 Then

            '    sel = "UPDATE webconsumidorestudioestado SET Actualizado = 0, Sesion  = 0, TipoInscripcion = '', FechaInscripcionUsuario = NULL WHERE Contador = " & ContadorCEE
            '    bd.Execute(sel, , , False)

            'Else
            '    sel = "UPDATE webconsumidorestudioestado SET Actualizado = 1, Sesion  = " & Sesion & ", TipoInscripcion = 'APP', FechaInscripcionUsuario = '" & Microsoft.VisualBasic.Format(FechaInscripcionUusario, "yyyyMMdd HH:mm:ss:fff") & "' , FechaActualizacionEnAinia = GETDATE() WHERE Contador = " & ContadorCEE
            '    'sel = "UPDATE webconsumidorestudioestado SET Actualizado = 1, FechaActualizacionEnAinia = GETDATE() WHERE Contador = " & ContadorCEE
            '    bd.Execute(sel, , , False)
            'End If


            bd.CerrarBD()

            clResul.Codigo = 0


            If CInt(clResul.Codigo) = -1 Then

                clResul.Mensaje = "Esta sesión está completa."
            Else

                If Sesion = -1 Then
                    clResul.Mensaje = "Inscripción cancelada correctamente"

                Else
                    clResul.Mensaje = "Inscripción realizada correctamente"

                    sel = "DELETE FROM ReservasEstudios WHERE ContadorEstudio = " & ContadorEstudio & " AND ContadorConsumidor = " & ContadorConsumidor & " AND Sesion=" & Sesion
                    bd.Execute(sel)

                End If



            End If





            Return clResul

        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel & " " & ex.Message)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function

    Private Function LlevaCuotas(ContadorEstudio As Integer) As Boolean

        Dim bd As New BaseDatos
        Dim Sel As String
        Dim Cuotas As Boolean
        Sel = "SELECT Cuotas FROM Estudios WHERE Contador = " & ContadorEstudio
        Cuotas = bd.Execute(Sel, False,, False)

        Return Cuotas
    End Function

    Private Sub InsertarReservasEnviarAvisosSesion(ContadorEstudio As Integer, Sesion As Integer, Cuotas As Boolean, Motivo As String)
        Dim Sel As String
        Dim bd As New BaseDatos
        Sel = "INSERT INTO ReservasEnviarAvisosSesion (ContadorEstudio, Sesion, Aleatorio, Fecha, Motivo, EstudioCuotas) VALUES (" &
                  ContadorEstudio &
                  ", '" & Sesion & "'" &
                  ", '', GETDATE()" &
                  ", '" & pf_ReplaceComillas(Motivo) & "'" &
                  ", " & pf_ReplaceTrueFalse(Cuotas) &
                  ")"
        bd.Execute(Sel)
    End Sub

    Private Function ObtenerDisponiblePorSesion(ContadorEstudio As Integer, Sesion As Integer) As Integer

        Dim Sel As String
        Dim bd As New BaseDatos
        Sel = "SELECT NumeroDeConsumidores - (SELECT COUNT(*) FROM ConsumidorEstudioEstado CEE" &
                " WHERE S.Numero = CEE.Sesion AND CEE.ContadorEstudio = S.ContadorEstudio " &
                " AND Estado = 'ACEPTADO') as Disponible " &
                " FROM Sesiones S " &
                " WHERE ContadorEstudio = " & ContadorEstudio & " AND Numero = '" & Sesion & "'"

        Dim DisponiblePorSesion As Integer
        DisponiblePorSesion = bd.Execute(Sel, False, 0)

        Return DisponiblePorSesion

    End Function
    Private Function ObtenerDisponibleSesion(Edad As Integer, Sexo As String, ContadorEstudio As Integer, Sesion As Integer, ContadorConsumidor As Integer, Cuotas As Boolean) As Integer



        Dim bd As BaseDatos


        Funciones.Configurar()
        bd = New BaseDatos

        Dim Sel As String


        Dim CampoABuscar As String
        If Sexo.ToString.ToUpper = "HOMBRE" Then
            CampoABuscar = "DisponibleHombres"
        Else
            CampoABuscar = "DisponibleMujeres"
        End If

        Dim CampoDisponible As String

        If Cuotas Then
            Sel = "SELECT CantidadFinal - Reclutados as Disponible FROM EstudiosCuotasTablaFinal WHERE Id = (SELECT IdTablaFinal FROM EstudiosCuotasConsumidoresTablaFinal WHERE IdEstudio = " & ContadorEstudio & " AND ContadorConsumidor = " & ContadorConsumidor & ") "


        Else
            Sel = "SELECT " & CampoABuscar & " FROM (" &
                                             " SELECT  Contador, EdadInicial, EdadFinal, " &
                                            " Hombres -(SELECT COUNT(*) FROM ConsumidorEstudioEstado CEE " &
                                            " WHERE CEE.ContadorConsumidor <> " & ContadorConsumidor & " AND CEE.ContadorEstudio = R.ContadorEstudio AND CEE.Sexo = 'HOMBRE'  AND Estado = 'ACEPTADO' AND CEE.Edad  >= R.EdadInicial " &
                                            " AND CEE.Edad  <= R.EdadFinal) AS DisponibleHombres, " &
                                            " Mujeres - (SELECT COUNT(*) FROM ConsumidorEstudioEstado CEE " &
                                            " WHERE CEE.ContadorConsumidor <> " & ContadorConsumidor & " AND CEE.ContadorEstudio = R.ContadorEstudio AND CEE.Sexo = 'MUJER' AND Estado = 'ACEPTADO' AND CEE.Edad  >= R.EdadInicial  AND" &
                                            " CEE.Edad  <= R.EdadFinal) AS DisponibleMujeres " &
                                            "  FROM RangosEdad R WHERE ContadorEstudio = " & ContadorEstudio & ") s" &
                                            " WHERE EdadInicial <= " & Edad & " AND EdadFinal >= " & Edad



        End If

        If bd.Execute(Sel, False) > 0 Then
            CampoDisponible = "Disponible"
        Else
            CampoDisponible = "0"
        End If

        Sel = "Select   " & CampoDisponible & "  as Disponible from " &
        " (SELECT   " &
        " NumeroDeConsumidores - ( select COUNT (*) from ConsumidorEstudioEstado CEE WHERE CEE.ContadorConsumidor <> " & ContadorConsumidor & " AND CEE.ContadorEstudio = S.ContadorEstudio AND CEE.Sesion = S.Numero and Estado = 'ACEPTADO' ) as Disponible " &
        " FROM Sesiones S WHERE ContadorEstudio = " & ContadorEstudio & " AND Numero = " & Sesion & ") S"




        Return bd.Execute(Sel, False)





    End Function



#End Region





#Region "ObtenerAuxiliaries"



    Public Function ObtenerProvincias() As List(Of String) Implements IwsAConsumer.ObtenerProvincias

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        '  Dim IdUsuarioAccede As Integer

        Try

            '  IdUsuarioAccede = ObtenerIdUsuario()


            bd = New BaseDatos
            Dim Mensajes As New List(Of String)

            Dim dtr As SqlClient.SqlDataReader
            sel = "SELECT Provincia FROM Provincias ORDER BY Contador"
            dtr = bd.ExecuteReader(sel)


            If dtr.HasRows Then
                While dtr.Read
                    Dim mensa As String
                    mensa = dtr("Provincia")

                    Mensajes.Add(mensa)
                End While
            End If

            dtr.Close()


            Return Mensajes



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function


    Public Function ObtenerNacionalidades() As List(Of String) Implements IwsAConsumer.ObtenerNacionalidades

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        '  Dim IdUsuarioAccede As Integer

        Try

            '  IdUsuarioAccede = ObtenerIdUsuario()


            bd = New BaseDatos
            Dim Mensajes As New List(Of String)

            Dim dtr As SqlClient.SqlDataReader
            sel = "SELECT Nacionalidad  FROM Nacionalidad ORDER BY Nacionalidad"
            dtr = bd.ExecuteReader(sel)


            If dtr.HasRows Then
                While dtr.Read
                    Dim mensa As String
                    mensa = dtr("Nacionalidad")

                    Mensajes.Add(mensa)
                End While
            End If

            dtr.Close()


            Return Mensajes



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function

    Public Function ObtenerProfesiones() As List(Of String) Implements IwsAConsumer.ObtenerProfesiones

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        '  Dim IdUsuarioAccede As Integer

        Try

            '  IdUsuarioAccede = ObtenerIdUsuario()


            bd = New BaseDatos
            Dim Mensajes As New List(Of String)

            Dim dtr As SqlClient.SqlDataReader
            sel = "SELECT Profesion  FROM Profesion ORDER BY Profesion"
            dtr = bd.ExecuteReader(sel)


            If dtr.HasRows Then
                While dtr.Read
                    Dim mensa As String
                    mensa = dtr("Profesion")

                    Mensajes.Add(mensa)
                End While
            End If

            dtr.Close()


            Return Mensajes



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function

    Public Function ObtenerNivelEstudios() As List(Of String) Implements IwsAConsumer.ObtenerNivelEstudios

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        '  Dim IdUsuarioAccede As Integer

        Try

            '  IdUsuarioAccede = ObtenerIdUsuario()


            bd = New BaseDatos
            Dim Mensajes As New List(Of String)

            Dim dtr As SqlClient.SqlDataReader
            sel = "SELECT NivelEstudios  FROM NivelEstudios ORDER BY NivelEstudios"
            dtr = bd.ExecuteReader(sel)


            If dtr.HasRows Then
                While dtr.Read
                    Dim mensa As String
                    mensa = dtr("NivelEstudios")

                    Mensajes.Add(mensa)
                End While
            End If

            dtr.Close()


            Return Mensajes



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function
    Public Function ObtenerEstablecimientosDeCompra() As List(Of String) Implements IwsAConsumer.ObtenerEstablecimientosDeCompra

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        '  Dim IdUsuarioAccede As Integer

        Try

            '  IdUsuarioAccede = ObtenerIdUsuario()


            bd = New BaseDatos
            Dim Mensajes As New List(Of String)

            Dim dtr As SqlClient.SqlDataReader
            sel = "SELECT EstablecimientosDeCompra  FROM EstablecimientosDeCompra ORDER BY EstablecimientosDeCompra"
            dtr = bd.ExecuteReader(sel)


            If dtr.HasRows Then
                While dtr.Read
                    Dim mensa As String
                    mensa = dtr("EstablecimientosDeCompra")

                    Mensajes.Add(mensa)
                End While
            End If

            dtr.Close()


            Return Mensajes



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function

    Public Function ObtenerResponsableDeLaCompra() As List(Of String) Implements IwsAConsumer.ObtenerResponsableDeLaCompra

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        '  Dim IdUsuarioAccede As Integer

        Try

            '  IdUsuarioAccede = ObtenerIdUsuario()


            bd = New BaseDatos
            Dim Mensajes As New List(Of String)

            Dim dtr As SqlClient.SqlDataReader
            sel = "SELECT ResponsableDeLaCompra  FROM ResponsableDeLaCompra ORDER BY ResponsableDeLaCompra"
            dtr = bd.ExecuteReader(sel)


            If dtr.HasRows Then
                While dtr.Read
                    Dim mensa As String
                    mensa = dtr("ResponsableDeLaCompra")

                    Mensajes.Add(mensa)
                End While
            End If

            dtr.Close()


            Return Mensajes



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function

    Public Function ObtenerAlergias() As List(Of clAlergias) Implements IwsAConsumer.ObtenerAlergias

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        '  Dim IdUsuarioAccede As Integer

        Try

            '  IdUsuarioAccede = ObtenerIdUsuario()


            bd = New BaseDatos
            Dim Mensajes As New List(Of String)

            Dim dtr As SqlClient.SqlDataReader



            sel = "SELECT Contador, Alergias, LlevaDescripcion  FROM Alergias ORDER BY Contador"
            dtr = bd.ExecuteReader(sel)


            Dim Res As New List(Of clAlergias)

            If dtr.HasRows Then
                While dtr.Read

                    Dim Re As New clAlergias

                    Re.Contador = dtr("Contador")
                    Re.Alergia = dtr("Alergias")
                    Re.LlevaDescripcion = dtr("LlevaDescripcion")

                    Res.Add(Re)

                End While
            End If

            dtr.Close()


            Return Res



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function


    Public Function ObtenerProductosPorcentajes() As List(Of clProductosPorcentajes) Implements IwsAConsumer.ObtenerProductosPorcentajes

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        '  Dim IdUsuarioAccede As Integer

        Try

            '  IdUsuarioAccede = ObtenerIdUsuario()


            bd = New BaseDatos
            Dim Mensajes As New List(Of String)

            Dim dtr As SqlClient.SqlDataReader



            sel = "SELECT Contador, Texto FROM ProductosFamiliar ORDER BY Contador"
            dtr = bd.ExecuteReader(sel)


            Dim Res As New List(Of clProductosPorcentajes)

            If dtr.HasRows Then
                While dtr.Read

                    Dim Re As New clProductosPorcentajes

                    Re.Contador = dtr("Contador")
                    Re.Texto = dtr("Texto")

                    Res.Add(Re)

                End While
            End If

            dtr.Close()


            Return Res



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function

    Public Function ObtenerPersonasConviven() As List(Of clPersonasConviven) Implements IwsAConsumer.ObtenerPersonasConviven

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        '  Dim IdUsuarioAccede As Integer

        Try

            '  IdUsuarioAccede = ObtenerIdUsuario()


            bd = New BaseDatos
            Dim Mensajes As New List(Of String)

            Dim dtr As SqlClient.SqlDataReader



            sel = "SELECT Contador, Texto FROM PersonasConviven ORDER BY Contador"
            dtr = bd.ExecuteReader(sel)


            Dim Res As New List(Of clPersonasConviven)

            If dtr.HasRows Then
                While dtr.Read

                    Dim Re As New clPersonasConviven

                    Re.Contador = dtr("Contador")
                    Re.Texto = dtr("Texto")

                    Res.Add(Re)

                End While
            End If

            dtr.Close()


            Return Res



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function

    Public Function ObtenerHorariosDisponibles() As List(Of clHorariosDisponibles) Implements IwsAConsumer.ObtenerHorariosDisponibles

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        '  Dim IdUsuarioAccede As Integer

        Try

            '  IdUsuarioAccede = ObtenerIdUsuario()


            bd = New BaseDatos
            Dim Mensajes As New List(Of String)

            Dim dtr As SqlClient.SqlDataReader

            sel = "SELECT Contador, Texto FROM HorariosDisponibles ORDER BY Contador"
            dtr = bd.ExecuteReader(sel)

            Dim Res As New List(Of clHorariosDisponibles)

            If dtr.HasRows Then
                While dtr.Read

                    Dim Re As New clHorariosDisponibles

                    Re.Contador = dtr("Contador")
                    Re.Texto = dtr("Texto")

                    Res.Add(Re)

                End While
            End If

            dtr.Close()


            Return Res



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function

    Public Function ObtenerIngresosFamiliares() As List(Of clIngresosFamiliares) Implements IwsAConsumer.ObtenerIngresosFamiliares

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        '  Dim IdUsuarioAccede As Integer

        Try

            '  IdUsuarioAccede = ObtenerIdUsuario()


            bd = New BaseDatos
            Dim Mensajes As New List(Of clIngresosFamiliares)

            Dim dtr As SqlClient.SqlDataReader



            sel = "SELECT Contador, IngresosFamiliares  as Texto FROM IngresosFamiliares ORDER BY Contador"
            dtr = bd.ExecuteReader(sel)


            Dim Res As New List(Of clIngresosFamiliares)

            If dtr.HasRows Then
                While dtr.Read

                    Dim Re As New clIngresosFamiliares

                    Re.Contador = dtr("Contador")
                    Re.Texto = dtr("Texto")

                    Res.Add(Re)

                End While
            End If

            dtr.Close()


            Return Res



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function

    Public Function ObtenerComoNosHasConocido() As List(Of String) Implements IwsAConsumer.ObtenerComoNosHasConocido


        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        '  Dim IdUsuarioAccede As Integer

        Try
            Configurar()
            bd = New BaseDatos

            Dim dtr As SqlClient.SqlDataReader

            sel = "SELECT ComoNosHasConocido  FROM ComoNosHasConocido ORDER BY ComoNosHasConocido"
            dtr = bd.ExecuteReader(sel)


            Dim Res As New List(Of String)

            If dtr.HasRows Then
                While dtr.Read

                    Res.Add(dtr("ComoNosHasConocido"))

                End While
            End If

            dtr = Nothing


            Return Res

        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function

    'Public Function ObtenerProducto(EAN As String, IdEncuesta As Integer) As clDatosProductosAConsumer Implements IwsAConsumer.ObtenerProducto

    '    Dim clResul As New clResultado
    '    Dim sel As String = String.Empty
    '    Dim bd As BaseDatos
    '    Dim IdUsuarioAccede As Integer

    '    Dim DatosProductosAConsumer As New clDatosProductosAConsumer
    '    Try

    '        IdUsuarioAccede = ObtenerIdUsuario()

    '        bd = New BaseDatos
    '        Dim dtr As SqlClient.SqlDataReader

    '        sel = "SELECT COUNT(*) " &
    '              " FROM ProductosEncuestasAConsumer PE WHERE IdEncuesta = " & IdEncuesta & " AND EAN = '" & pf_ReplaceComillas(EAN) & "'"
    '        Dim Cuantos As Integer
    '        Cuantos = bd.Execute(sel, False, 0, False)

    '        If Cuantos = 0 Then
    '            clResul.Codigo = -1
    '            clResul.Mensaje = "El producto seleccionado no se encuentra en el cuestionario"
    '            bd.CerrarBD()
    '            DatosProductosAConsumer.EAN = -1
    '            DatosProductosAConsumer.Descripcion = "El producto seleccionado no se encuentra en el cuestionario"
    '            Return DatosProductosAConsumer
    '        End If


    '        sel = "SELECT EAN, Descripcion, UrlFoto, Nombre" &
    '              " FROM ProductosAConsumer WHERE EAN = '" & pf_ReplaceComillas(EAN) & "'"
    '        dtr = bd.ExecuteReader(sel)


    '        If dtr.HasRows Then
    '            While dtr.Read


    '                DatosProductosAConsumer.EAN = dtr("EAN")
    '                DatosProductosAConsumer.Descripcion = dtr("Descripcion")
    '                DatosProductosAConsumer.UrlFoto = dtr("UrlFoto")
    '                DatosProductosAConsumer.Nombre = dtr("Nombre")


    '            End While
    '        End If

    '        dtr.Close()


    '        Return DatosProductosAConsumer



    '    Catch ex As Exception

    '        Dim NombreFuncion As String = ObtenerNombreFuncion()

    '        EscribirEnControl("Error " & NombreFuncion & ": " & sel)

    '        clResul.Codigo = GL_CodigoErrorGeneral
    '        clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

    '        EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

    '        Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
    '        Throw fe

    '    End Try

    'End Function
    'Public Function ObtenerEncuestas() As List(Of clDatosEncuestas) Implements IwsAConsumer.ObtenerEncuestas

    '    Dim clResul As New clResultado
    '    Dim sel As String = String.Empty
    '    Dim bd As BaseDatos
    '    Dim IdUsuarioAccede As Integer

    '    Try

    '        IdUsuarioAccede = ObtenerIdUsuario()


    '        bd = New BaseDatos
    '        Dim dtr As SqlClient.SqlDataReader

    '        sel = "SELECT IdSurveyMonkey, Titulo, Enlace, EAN, Descripcion, UrlImagen" &
    '              ", CONVERT (BIT, CASE WHEN (SELECT COUNT(*) FROM ProductosEncuestasAConsumer WHERE IdEncuesta = E.Contador) > 0 THEN 1 ELSE 0 END ) AS  Escanear " &
    '              ", EscaneoObligatorio " &
    '              " FROM EncuestasConsumidoresAConsumer E WHERE ContadorConsumidor = " & IdUsuarioAccede & " ORDER BY IdSurveyMonkey"
    '        dtr = bd.ExecuteReader(sel)


    '        Dim Res As New List(Of clDatosEncuestas)

    '        If dtr.HasRows Then
    '            While dtr.Read

    '                Dim Re As New clDatosEncuestas

    '                Re.IdSurveyMonkey = dtr("IdSurveyMonkey")
    '                Re.Titulo = dtr("Titulo")
    '                Re.Enlace = dtr("Enlace")
    '                Re.EAN = dtr("EAN")
    '                Re.Descripcion = dtr("Descripcion")
    '                Re.UrlImagen = dtr("UrlImagen")
    '                Re.Escanear = dtr("Escanear")
    '                Re.EscaneoObligatorio = dtr("EscaneoObligatorio")


    '                Res.Add(Re)

    '            End While
    '        End If

    '        dtr.Close()


    '        Return Res



    '    Catch ex As Exception

    '        Dim NombreFuncion As String = ObtenerNombreFuncion()

    '        EscribirEnControl("Error " & NombreFuncion & ": " & sel)

    '        clResul.Codigo = GL_CodigoErrorGeneral
    '        clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

    '        EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

    '        Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
    '        Throw fe

    '    End Try

    'End Function



    Public Function ValidarProductoEncuesta(EAN As String, IdEncuesta As Integer) As clResultado Implements IwsAConsumer.ValidarProductoEncuesta

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        Dim IdUsuarioAccede As Integer

        Try

            IdUsuarioAccede = ObtenerIdUsuario()

            bd = New BaseDatos

            sel = "SELECT COUNT(*) " &
                  " FROM ProductosEncuestasAConsumer PE WHERE IdEncuesta = " & IdEncuesta & " AND EAN = '" & pf_ReplaceComillas(EAN) & "'"
            Dim Cuantos As Integer
            Cuantos = bd.Execute(sel, False, 0, False)

            If Cuantos = 0 Then
                clResul.Codigo = -1
                clResul.Mensaje = "El producto seleccionado no se encuentra en el cuestionario"
            Else
                clResul.Codigo = 0
                clResul.Mensaje = ""
            End If

            bd.CerrarBD()
            Return clResul


        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function
    Public Function ObtenerEncuestas() As List(Of clDatosEncuestas) Implements IwsAConsumer.ObtenerEncuestas

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos
        Dim IdUsuarioAccede As Integer

        Try

            IdUsuarioAccede = ObtenerIdUsuario()


            bd = New BaseDatos
            Dim dtr As SqlClient.SqlDataReader
            ',EC.Titulo as  TituloEncuesta
            sel = "SELECT EC.IdEncuesta, EC.IdSurveyMonkey, EC.Enlace as EnlaceEncuesta " &
                  " , CASE WHEN (SELECT ContadorPadre FROM Consumidores C WHERE C.Contador = EC.ContadorConsumidor) = 0 THEN '' ELSE 'HIJO - ' + RTRIM((SELECT Nombre + ' ' + Apellido1 + ' ' + Apellido2 FROM Consumidores C WHERE C.Contador = EC.ContadorConsumidor)) END + ' ' + EC.Titulo AS TituloEncuesta" &
                  ", (SELECT COUNT(*) FROM ProductosEncuestasAConsumer WHERE IdEncuesta = EC.IdEncuesta) AS  CuantosProductos" &
                  ", E.EscaneoObligatorio" &
                  " FROM EncuestasConsumidoresAConsumer EC INNER JOIN  EncuestasEstudiosAConsumer E ON EC.IdEncuesta = E.Contador" &
                  " WHERE (ContadorConsumidor = " & IdUsuarioAccede & " OR (SELECT ContadorPadre FROM Consumidores C WHERE C.Contador = EC.ContadorConsumidor) = " & IdUsuarioAccede & ")" &
                  " AND EC.FechaNotificacion IS NOT NULL" &
                  " AND EC.FechaEncuestaRespondida IS NULL" &
                  " AND E.FechaFinPublicadoEnSM IS NULL " &
                  " AND EC.FechaEncuestaRespondida IS NULL " &
                  " ORDER BY EC.FechaLink DESC"
            EscribirEnControl("Sel Encuestas: " & sel)
            dtr = bd.ExecuteReader(sel)








            Dim Res As New List(Of clDatosEncuestas)

            If dtr.HasRows Then
                While dtr.Read

                    Dim Re As New clDatosEncuestas

                    Re.IdEncuesta = dtr("IdEncuesta")
                    Re.IdSurveyMonkey = dtr("IdSurveyMonkey")
                    Re.TituloEncuesta = dtr("TituloEncuesta")
                    Re.EnlaceEncuesta = dtr("EnlaceEncuesta")
                    Re.CuantosProductos = dtr("CuantosProductos")
                    Re.Enlace = dtr("EnlaceEncuesta")

                    If dtr("CuantosProductos") = 0 Then
                        Re.NombreProducto = ""
                        Re.EAN = ""
                        Re.DescripcionProducto = ""
                        Re.UrlImagenProducto = ""
                        Re.Escanear = False
                        Re.EscaneoObligatorio = False
                    Else
                        If dtr("CuantosProductos") = 1 Then

                            Dim dtrProd As SqlClient.SqlDataReader
                            Dim bdProd As New BaseDatos

                            sel = "SELECT EAN, Descripcion as DescripcionProducto, UrlFoto as UrlImagenProducto, Nombre " &
                            " FROM ProductosAConsumer WHERE EAN IN (SELECT EAN FROM ProductosEncuestasAConsumer WHERE IdEncuesta= " & pf_ReplaceComillas(dtr("IdEncuesta")) & ")"

                            dtrProd = bdProd.ExecuteReader(sel)


                            If dtrProd.HasRows Then
                                dtrProd.Read()

                                Re.NombreProducto = dtrProd("Nombre")
                                Re.EAN = dtrProd("EAN")
                                Re.DescripcionProducto = dtrProd("DescripcionProducto")
                                Re.UrlImagenProducto = dtrProd("UrlImagenProducto")

                                Re.Escanear = True
                                Re.EscaneoObligatorio = dtr("EscaneoObligatorio")


                            End If

                            dtrProd.Close()



                        Else
                            Re.EAN = ""
                            Re.NombreProducto = "Varios Productos"
                            Re.DescripcionProducto = "Varios Productos"
                            Re.UrlImagenProducto = ""
                            Re.Escanear = True
                            Re.EscaneoObligatorio = dtr("EscaneoObligatorio")
                        End If
                    End If



                    Res.Add(Re)

                End While
            End If

            dtr.Close()


            Return Res



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message & " - " & sel

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function

    Public Function FinEncuestas(jsonstr As IO.Stream) As HttpStatusCode Implements IwsAConsumer.FinEncuestas

        Dim clResul As New clResultado
        Dim sel As String = String.Empty
        Dim bd As BaseDatos


        Try
            Configurar()
            clResul.Codigo = 11
            bd = New BaseDatos
            sel = "INSERT INTO FinEncuesta (Fecha) values (getdate())"
            Return HttpStatusCode.OK



        Catch ex As Exception

            Dim NombreFuncion As String = ObtenerNombreFuncion()

            EscribirEnControl("Error " & NombreFuncion & ": " & sel)

            clResul.Codigo = GL_CodigoErrorGeneral
            clResul.Mensaje = ObtenerTexotOrigen() & " - " & NombreFuncion & "Error general." & ex.Message & " - " & sel

            EscribeLog(clResul.Mensaje & vbCrLf & sel, , clResul.Codigo)

            Dim fe As WebFaultException(Of clResultado) = New WebFaultException(Of clResultado)(clResul, HttpStatusCode.BadRequest)
            Throw fe

        End Try

    End Function

#End Region


#Region "Privadas"

    Private Function PrepararTexto(ByVal ContadorEstudio As Integer) As String


        Dim Texto As String = ""
        Dim TextoFechas As String = ""

        Dim Sel As String = ""

        Dim TextoEspecifico As String = ""
        Dim IncluirTextoEspecifico As Boolean
        Dim Minutos As Integer
        Dim Remuneracion As Integer
        Dim Ciudad As String

        Dim Fechas As New List(Of Date)

        Dim dtrTextos As SqlDataReader
        Dim bdTextos As New BaseDatos


        Sel = "SELECT Mensaje FROM Comunicaciones WHERE Tipo = 'CONSUMODATA ONLINE' AND Contador =  " & ContadorEstudio
        TextoEspecifico = bdTextos.Execute(Sel, False, , False)

        Sel = "SELECT  IncluirTextoPredeterminadoAlPublicar,Minutos,Remuneracion,Ciudad FROM Estudios WHERE Contador = " & ContadorEstudio
        dtrTextos = bdTextos.ExecuteReader(Sel)

        If dtrTextos.HasRows Then
            dtrTextos.Read()
            IncluirTextoEspecifico = dtrTextos("IncluirTextoPredeterminadoAlPublicar")
            Minutos = dtrTextos("Minutos")
            Remuneracion = dtrTextos("Remuneracion")
            Ciudad = dtrTextos("Ciudad")
        Else
            dtrTextos.Close()
            Return ""
        End If
        dtrTextos.Close()



        If Not IncluirTextoEspecifico Then
            bdTextos.CerrarBD()
            Texto = TextoEspecifico
            Return Texto
        End If



        Sel = "SELECT Telefono FROM CiudadesEstudio WHERE CiudadesEstudio = '" & Funciones.pf_ReplaceComillas(Ciudad) & "'"
        Dim Telefono As String = bdTextos.Execute(Sel, False, , False)

        Sel = "SELECT Clasificacion FROM Estudios WHERE Contador = " & ContadorEstudio
        Dim Clasificacion As String = bdTextos.Execute(Sel, False, , False)



        Sel = "SELECT * FROM TextosPublicacionEstudios"
        dtrTextos = bdTextos.ExecuteReader(Sel)

        If dtrTextos.HasRows Then
            Texto = ""
            dtrTextos.Read()
            Texto = dtrTextos("Texto1") & TextoFechas & "."
            If Clasificacion <> "PRESENCIAL" Then
                Texto = Texto & vbCrLf & "La remuneracion será de " & Remuneracion & " €"
            Else
                Texto = Texto & vbCrLf & dtrTextos("Texto2") & " " & Minutos & dtrTextos("Texto3") & " " & Remuneracion & " €"
            End If

            'Texto = Texto & vbCrLf & dtrTextos("Texto4")

            Texto = Texto & vbCrLf & "Para inscribirte en el estudio debes pinchar en el botón ""Inscribirse"" y elegir la hora que más te interese. Siempre que quieras puedes acceder a tu perfil para cambiar de hora y/o cancelar tu asistencia pinchando en botón ""no podré asistir"" hasta 30 minutos antes de la sesión. En el caso que no asistas sin notificarlo, podrás tener menos opciones de participar en estudios. Esa plaza libre podría haber sido ocupada por otro consumidor. "
            Texto = Texto & vbCrLf & vbCrLf & "No podrás inscribirte al estudio si no tienes registrado tu número de cuenta IBAN en tu perfil. Es necesario para remunerarte el estudio."

            If TextoEspecifico <> "" Then
                Texto = Texto & vbCrLf & vbCrLf & TextoEspecifico & vbCrLf
            End If

            'Texto = Texto & vbCrLf & dtrTextos("Texto5")

            Dim TextoPuntual As String
            TextoPuntual = dtrTextos("Texto5")

            If Ciudad = "MADRID" Then
                TextoPuntual = Replace(TextoPuntual, "Debes ser puntual", "Debes ser puntual, si llegas más de 5 minutos tarde no podrás acceder al test")
            End If

            Texto = Texto & vbCrLf & vbCrLf & TextoPuntual


            If Ciudad = "MADRID" Then
                Texto = Texto & vbCrLf & "No puedes venir acompañado"
            End If


            'Texto = Texto & vbCrLf & dtrTextos("Texto6")

            Texto = Texto & vbCrLf & vbCrLf & "Confirmaremos tu asistencia el día antes del estudio a través de un sms/mensaje app ainia Consumer. "
            Texto = Texto & vbCrLf & vbCrLf & "Ante cualquier duda puedes contactar con nosotros a través de consumidores@ainia.es o llamando/enviando Whatsapp al 674840322"




            Texto = Texto & vbCrLf & vbCrLf & "Muchas gracias por tu colaboración"
            Texto = Texto & vbCrLf

        End If
        dtrTextos.Close()
        bdTextos.CerrarBD()
        SqlConnection.ClearPool(bdTextos.cn)

        Return Texto

    End Function

    Private Function ObtenerDiaSemanaNumIngles(Dia As String) As Integer

            Select Case Dia
                Case "LUN"
                    Return 2
                Case "MAR"
                    Return 3
                Case "MIE"
                    Return 4
                Case "JUE"
                    Return 5
                Case "VIE"
                    Return 6
                Case "SAB"
                    Return 7
                Case "DOM"
                    Return 1
            End Select
        End Function
        Private Function ObtenerDiaSemanaDesdeFecha(Fecha As Date) As String

            Dim Dia As Integer
            Dia = DatePart(DateInterval.Weekday, Fecha, Microsoft.VisualBasic.FirstDayOfWeek.Monday)


            Select Case Dia
                Case 1
                    Return "LUN"
                Case 2
                    Return "MAR"
                Case 3
                    Return "MIE"
                Case 4
                    Return "JUE"
                Case 5
                    Return "VIE"
                Case 6
                    Return "SAB"
                Case 7
                    Return "DOM"
            End Select
        End Function
        Private Function ObtenerDiaSemanaDesdeNumero(Dia As Integer) As String

            Select Case Dia
                Case 1
                    Return "LUN"
                Case 2
                    Return "MAR"
                Case 3
                    Return "MIE"
                Case 4
                    Return "JUE"
                Case 5
                    Return "VIE"
                Case 6
                    Return "SAB"
                Case 7
                    Return "DOM"
            End Select
        End Function
        Private Function EsSabado(Fecha As Date) As Boolean

            If Fecha.ToString("ddd", New Globalization.CultureInfo("es-ES")).ToUpper = "SAB" Or Fecha.ToString("ddd", New Globalization.CultureInfo("es-ES")).ToUpper = "SA." Or Fecha.ToString("ddd", New Globalization.CultureInfo("es-ES")).ToUpper = "SÁ." Or Fecha.ToString("ddd", New Globalization.CultureInfo("es-ES")).ToUpper = "SA." Or Fecha.ToString("ddd", New Globalization.CultureInfo("es-ES")).ToUpper = "SÁB" Then
                Return True
            Else
                Return False
            End If

        End Function
        Private Function EsDomingo(Fecha As Date) As Boolean
            If Fecha.ToString("ddd", New Globalization.CultureInfo("es-ES")).ToUpper = "DOM" Or Fecha.ToString("ddd", New Globalization.CultureInfo("es-ES")).ToUpper = "DO." Then
                Return True
            Else
                Return False
            End If

        End Function
        Private Function ObtnerFechaDeTexto(strFecha As String) As Date

            'Formato MM/dd/yyyy
            Dim PosEspacio As Integer
            PosEspacio = InStr(strFecha, " ", CompareMethod.Text)

            If PosEspacio > 0 Then
                strFecha = Microsoft.VisualBasic.Left(strFecha, PosEspacio - 1)
            End If


            strFecha = Replace(strFecha, "-", "/")
            strFecha = Replace(strFecha, ".", "/")

            Dim PosPrimeraBarra As Integer
            Dim PosSegundaBarra As Integer
            Dim Dia As Integer
            Dim Mes As Integer
            Dim Ano As Integer

            PosPrimeraBarra = InStr(strFecha, "/", CompareMethod.Text)
            PosSegundaBarra = InStr(PosPrimeraBarra + 1, strFecha, "/", CompareMethod.Text)

            Mes = CInt(Microsoft.VisualBasic.Left(strFecha, PosPrimeraBarra - 1))
            Dia = CInt(Microsoft.VisualBasic.Mid(strFecha, PosPrimeraBarra + 1, PosSegundaBarra - PosPrimeraBarra - 1))
            Ano = CInt(Microsoft.VisualBasic.Right(strFecha, Len(strFecha) - (PosSegundaBarra)))

            Return DateSerial(Ano, Mes, Dia)

        End Function


    Private Sub ComprobarYCrearTablaFechas(Ano As Integer)
            Dim bd As New BaseDatos
            Dim Sel As String
            Dim Cuantos As Integer

            Sel = "SELECT COUNT(*) FROM Fechas WHERE YEAR(Fecha) = " & Ano
            Cuantos = bd.Execute(Sel, False, 0, False)
            If Cuantos > 0 Then
                bd.CerrarBD()
                Return
            End If

            Dim FechaInicial As Date = CDate("01/01/" & Ano)

            For i = 0 To DateDiff(DateInterval.Day, FechaInicial, CDate("31/12/" & Ano))

                Dim Fecha As Date = DateAdd(DateInterval.Day, i, FechaInicial)
                Sel = "INSERT INTO Fechas (Fecha) VALUES ('" & Microsoft.VisualBasic.Format(Fecha, "yyyyMMdd") & "') "
                bd.Execute(Sel,,, False)
            Next


        End Sub
#End Region







End Class



