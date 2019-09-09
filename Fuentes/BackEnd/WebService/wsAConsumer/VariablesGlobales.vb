Module VariablesGlobales

    Public GL_Contador As Integer

    Public GL_InicioTiempo As Date
    Public Const GL_CodigoErrorGeneral As Integer = -999
    'Public GL_DEBUG As String
    Public Const GL_VACIO As String = ""

    Public Const GL_CUESTIONARIO_RECLUTAMIENTO As String = "CUESTIONARIO RECLUTAMIENTO"
    Public Const GL_CUESTIONARIO_PRODUCTO As String = "CUESTIONARIO PRODUCTO"
    Public Const GL_INFORME_DEFINITIVO As String = "INFORME DEFINITIVO"
    Public Const GL_INFORME_ADELANTO As String = "INFORME ADELANTO"
    Public Const GL_TICKET_COMPRA As String = "TICKET COMPRA"
    Public Const GL_RESUMEN_COMPRAS As String = "RESUMEN COMPRAS"
    Public Const GL_DOCS_ADICIONALES As String = "DOCS. ADICIONALES"
    Public Const GL_DOCS_CLIENTE As String = "DOCS. CLIENTE"

    Public Class clMensajesDeError

        Dim NombreFuncion As String

        Sub New()

            Try
                Dim st As New System.Diagnostics.StackTrace()
                NombreFuncion = st.GetFrame(1).GetMethod().Name
            Catch ex As Exception
                NombreFuncion = ""
            End Try



            LlenarMensajesDeError()
        End Sub

        Public ErrorConfigurarCadenaConexion As New clResultado
        Public ErrorAccesoAWebService As New clResultado
        Public ErroFaltaParametroUsuarios As New clResultado
        Public ErroFaltaParametroPass As New clResultado
        Public ErroFaltaParametro As New clResultado



        Private Sub LlenarMensajesDeError()

            ErrorConfigurarCadenaConexion.Codigo = -11
            ErrorConfigurarCadenaConexion.Mensaje = NombreFuncion & " Error al configurar la cadena de conexion."

            'Cuando no cuadra el usuario y contraseña que utilizamos para acceder al web service,
            'NO tiene nada que ver con usuarios y contraseñas de base de datos o de usuarios de la aplicación
            ErrorAccesoAWebService.Codigo = -12
            ErrorAccesoAWebService.Mensaje = NombreFuncion & " Error de acceso. Autenticación no válida."

            ErroFaltaParametroUsuarios.Codigo = -13
            ErroFaltaParametroUsuarios.Mensaje = NombreFuncion & " Falta parámetro Usuarios."

            ErroFaltaParametroPass.Codigo = -14
            ErroFaltaParametroPass.Mensaje = NombreFuncion & " Falta parámetro Pass."

            ErroFaltaParametro.Codigo = -15
            ErroFaltaParametro.Mensaje = NombreFuncion & " Falta parámetro en la llamada a la función."


        End Sub





        '= "ErrorConfigurarCadenaConexion"
    End Class

 

 

     
 





End Module
