' NOTA: puede usar el comando "Cambiar nombre" del menú contextual para cambiar el nombre de interfaz "IwsAConsumer" en el código y en el archivo de configuración a la vez.

<ServiceContract()>
Public Interface IwsAConsumer

    <OperationContract()>
    Function GetData(ByVal value As Integer) As String

    <OperationContract()>
    Function GetDataUsingDataContract(ByVal composite As CompositeType) As CompositeType

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function LeerControl(Cuantos As Integer) As List(Of clDatosControl)

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function CambiarRutaAwsportalempleado() As String

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function CambiarRutaALocalHost() As String

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function CambiarRutaA172_26_1_9() As String

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function CambiarRutaA213_229_136_118() As String

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerEstadoBaja() As clResultado

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function CerrarSesion(ByVal RegistrationID As String) As clResultado

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerInfoConsumidor() As clInfoConsumidor

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerProvincias() As List(Of String)


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerNacionalidades() As List(Of String)

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerProfesiones() As List(Of String)

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerResponsableDeLaCompra() As List(Of String)

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerNivelEstudios() As List(Of String)

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerEstablecimientosDeCompra() As List(Of String)
    'TODO: agregue aquí sus operaciones de servicio

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerAlergias() As List(Of clAlergias)

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerPersonasConviven() As List(Of clPersonasConviven)


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerProductosPorcentajes() As List(Of clProductosPorcentajes)



    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerHorariosDisponibles() As List(Of clHorariosDisponibles)

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerComoNosHasConocido() As List(Of String)

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerIngresosFamiliares() As List(Of clIngresosFamiliares)


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="POST", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ModificarConsumidor(ByVal InfoConsumidor As clInfoConsumidor) As clResultado

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="POST", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function AltaConsumidor(ByVal InfoConsumidor As clInfoConsumidor) As clResultado

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="POST", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function AltaPendienteRegistro(ByVal InfoConsumidor As clInfoPteRegistro) As clResultado

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ValidarEmail(Codigo As String) As clResultado

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function PonerEmailPendiente(Codigo As String) As clResultado


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerEstudios(Tipo As Integer) As List(Of clEstudios)


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerEstudioDetalle(ContadorEstudio As Integer, ContadorConsumidor As Integer) As List(Of clEstudioDetalle)


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function CambiarContrasenaDentro(ByVal Pass As String) As clResultado


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function CambiarContrasenaFuera_1(ByVal Usu As String) As clResultado

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function CambiarContrasenaFuera_2(ByVal Pass As String) As clResultado

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function CambiarContrasenaFuera_3(ByVal Codigo As String) As clResultado


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerToken(Usuario As String, Pass As String, Origen As String) As clDatosValidacion

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerTokenConsumidorDesdeAinia(ContadorConsumidor As Integer) As clDatosValidacion


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="POST", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function AltaPendienteRegistroAPP(ByVal InfoConsumidor As clInfoConsumidor) As clResultado

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ValidarCodigoAltaAPP(ByVal Email As String, ByVal Codigo As String) As clResultado


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="POST", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function AltaDispositivo(ByVal DatosDispositivo As clDatosDispositivo) As clResultado

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerEncuestas() As List(Of clDatosEncuestas)

    '<OperationContract()>
    '<FaultContract(GetType(clResultado))>
    '<WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    'Function ObtenerProducto(EAN As String, IdEncuesta As Integer) As clDatosProductosAConsumer


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ValidarProductoEncuesta(EAN As String, IdEncuesta As Integer) As clResultado


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ActualizarInscripcionAEstudio(Clave As String, TipoInscripcion As String) As clResultado


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerMensajeEstudio(ContadorEstudio As Integer) As clResultado
    '<OperationContract()>
    '<FaultContract(GetType(clResultado))>
    '<WebInvoke(Method:="POST", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    'Function ActualizarConsumidores(RegistroPendiente As c_clCEE) As clResultado

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="POST", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function AltaConversacionChat(ByVal InfoConversacionChat As clInfoConversacionChat) As clResultado

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerUlitmosChats() As List(Of clInfoConversacionChat)

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function BuscarConsumidorChat(TextoBusqueda As String) As List(Of clInfoConversacionChat)

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="POST", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function FinEncuestas(jsonstr As IO.Stream) As System.Net.HttpStatusCode


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function PruebaWebHook(ByVal survey_id As String, ByVal user_id As String) As clResultado


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="POST", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function PruebaWebHookPOST(ByVal FinEncuesta As clFinEncuesta) As clResultado

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="POST", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function EncuestaCompletadaWebHook(ByVal FinEncuesta As clFinEncuesta) As clResultado

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function VerPruebaWebHook() As List(Of clVerPruebasWebHook)


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function SolicitarBaja(TipoBaja As String) As clResultado

    <OperationContract()>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function VerPruebaWebHook2() As System.Net.HttpStatusCode

    <OperationContract()>
    <WebInvoke(Method:="POST", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function VerPruebaWebHook3() As System.Net.HttpStatusCode


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="POST", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function PubicarVersionAPP(ByVal DatosAPP As clDatosAPP) As clResultado

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerVersionAPP() As clDatosAPP


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="POST", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ValidarDispositivo(ByVal DatosDispositivo As clDatosDispositivo) As clResultado


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function PrevioBaja(Codigo As String) As clResultado


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function PonerEnReserva(ContadorEstudio As Integer, Sesion As Integer) As clResultado

    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="POST", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function EnviarAudio(ByVal Audio As clRespuestasAudios) As clResultado


    <OperationContract()>
    <FaultContract(GetType(clResultado))>
    <WebInvoke(Method:="GET", ResponseFormat:=WebMessageFormat.Json, RequestFormat:=WebMessageFormat.Json, BodyStyle:=WebMessageBodyStyle.WrappedRequest)>
    Function ObtenerVersionAPP2(Plataforma As String) As clDatosAPP

End Interface

' Utilice un contrato de datos, como se ilustra en el ejemplo siguiente, para agregar tipos compuestos a las operaciones de servicio.

<DataContract()>
Public Class clVerPruebasWebHook
    <DataMember()>
    Public Property Texto As String
    <DataMember()>
    Public Property Fecha As String
End Class


<DataContract()>
Public Class CompositeType

    <DataMember()>
    Public Property BoolValue() As Boolean

    <DataMember()>
    Public Property StringValue() As String

End Class

<DataContract()>
Public Class clFinEncuesta

    <DataMember()>
    Public Property collector_id As String

    <DataMember()>
    Public Property survey_id As String

    <DataMember()>
    Public Property recipient_id As String

    <DataMember()>
    Public Property respondent_id As String

    <DataMember()>
    Public Property completado As Boolean
End Class

<DataContract()>
Public Class clDatosFinEncuesta
    Public Property name As String
    Public Property filter_type As String
    Public Property filter_id As String
    Public Property event_type As String
    Public Property event_id As String
    Public Property object_type As String
    Public Property object_id As String
    Public Property event_datetime As DateTime
    Public Property resources As clFinEncuesta
End Class

<DataContract()>
Public Class c_clCEE


    <DataMember()>
    Public Property ContadorEstudio As Integer

    <DataMember()>
    Public Property ContadorConsumidor As Integer

    <DataMember()>
    Public Property Estado As String

    <DataMember()>
    Public Property Pass As String

    <DataMember()>
    Public Property Nombre As String

    <DataMember()>
    Public Property Sexo As String

    <DataMember()>
    Public Property Sesion As Integer

    <DataMember()>
    Public Property Edad As Integer

    <DataMember()>
    Public Property Actualizado As Boolean

    <DataMember()>
    Public Property NIF As String

    <DataMember()>
    Public Property TipoInscripcion As String


End Class
<DataContract()>
Public Class clResultado

    <DataMember()>
    Public Property Codigo As Integer

    <DataMember()>
    Public Property Mensaje As String

    <DataMember()>
    Public Property InformacionAdicional As String

    <DataMember()>
    Public Property InformacionAdicional2 As String

    <DataMember()>
    Public Property InformacionAdicional3 As String
End Class


<DataContract()>
Public Class clDatosDispositivo


    Public Property ContadorConsumidor As Integer

    <DataMember()>
    Public Property RegistrationID As String

    Public Property FechaAlta As DateTime

    <DataMember()>
    Public Property VersionAPP As String

    <DataMember()>
    Public Property PlayerIdOneSignal As String

    <DataMember()>
    Public Property VersionSO As String

    <DataMember()>
    Public Property Plataforma As String



End Class


<DataContract()>
Public Class clInfoHijo

    Sub New()

    End Sub

    Sub New(pContador As Integer, pNombre As String, pApellido1 As String, pApellido2 As String, pSexo As String, pAnoDeNacimiento As Integer, pDiaDeNacimiento As Integer, pMesDeNacimiento As Integer)
        Contador = pContador
        Nombre = pNombre
        Apellido1 = pApellido1
        Apellido2 = pApellido2
        Sexo = pSexo
        AnoDeNacimiento = pAnoDeNacimiento
        DiaDeNacimiento = pDiaDeNacimiento
        MesDeNacimiento = pMesDeNacimiento
    End Sub


    <DataMember()>
    Public Property Contador() As Integer
        Get
            Return m_Contador
        End Get
        Set(value As Integer)
            m_Contador = value
        End Set
    End Property
    Private m_Contador As Integer

    <DataMember()>
    Public Property Nombre() As String
        Get
            Return m_Nombre
        End Get
        Set(value As String)
            m_Nombre = value
        End Set
    End Property
    Private m_Nombre As String


    <DataMember()>
    Public Property Apellido2() As String
        Get
            Return m_Apellido2
        End Get
        Set(value As String)
            m_Apellido2 = value
        End Set
    End Property
    Private m_Apellido2 As String

    <DataMember()>
    Public Property Apellido1() As String
        Get
            Return m_Apellido1
        End Get
        Set(value As String)
            m_Apellido1 = value
        End Set
    End Property
    Private m_Apellido1 As String

    <DataMember()>
    Public Property Sexo() As String
        Get
            Return m_Sexo
        End Get
        Set(value As String)
            m_Sexo = value
        End Set
    End Property
    Private m_Sexo As String

    <DataMember()>
    Public Property AnoDeNacimiento() As Integer
        Get
            Return m_AnoDeNacimiento
        End Get
        Set(value As Integer)
            m_AnoDeNacimiento = value
        End Set
    End Property
    Private m_AnoDeNacimiento As Integer

    <DataMember()>
    Public Property DiaDeNacimiento() As Integer
        Get
            Return m_DiaDeNacimiento
        End Get
        Set(value As Integer)
            m_DiaDeNacimiento = value
        End Set
    End Property
    Private m_DiaDeNacimiento As Integer


    <DataMember()>
    Public Property MesDeNacimiento() As Integer
        Get
            Return m_MesDeNacimiento
        End Get
        Set(value As Integer)
            m_MesDeNacimiento = value
        End Set
    End Property
    Private m_MesDeNacimiento As Integer


    <DataMember()>
    Public Property FechaDeNacimiento() As Nullable(Of DateTime)
        Get
            Return m_FechaDeNacimiento
        End Get
        Set(value As Nullable(Of DateTime))
            m_FechaDeNacimiento = value
        End Set
    End Property
    Private m_FechaDeNacimiento As Nullable(Of DateTime)


End Class


<DataContract()>
Public Class clInfoPteRegistro

    <DataMember()>
    Public Property Email As String

    <DataMember()>
    Public Property Pass As String

    <DataMember()>
    Public Property APP_WEB As String

End Class
<DataContract()>
Public Class clInfoConsumidor

    <DataMember()>
    Public Property Disponiblidad As List(Of String)

    <DataMember()>
    Public Property AceptaPoliticaPrivacidad As Boolean

    <DataMember()>
    Public Property AceptaUsuDatosEncuestas As Boolean

    <DataMember()>
    Public Property PoliticaPrivacidadAceptada As Boolean

    <DataMember()>
    Public Property Contador() As Integer
        Get
            Return m_Contador
        End Get
        Set(value As Integer)
            m_Contador = value
        End Set
    End Property
    Private m_Contador As Integer

    <DataMember()>
    Public Property Nombre() As String
        Get
            Return m_Nombre
        End Get
        Set(value As String)
            m_Nombre = value
        End Set
    End Property
    Private m_Nombre As String

    <DataMember()>
    Public Property Apellido2() As String
        Get
            Return m_Apellido2
        End Get
        Set(value As String)
            m_Apellido2 = value
        End Set
    End Property
    Private m_Apellido2 As String

    <DataMember()>
    Public Property Apellido1() As String
        Get
            Return m_Apellido1
        End Get
        Set(value As String)
            m_Apellido1 = value
        End Set
    End Property
    Private m_Apellido1 As String


    <DataMember()>
    Public Property NIF() As String
        Get
            Return m_NIF
        End Get
        Set(value As String)
            m_NIF = value
        End Set
    End Property
    Private m_NIF As String

    <DataMember()>
    Public Property TelefonoMovil() As String
        Get
            Return m_TelefonoMovil
        End Get
        Set(value As String)
            m_TelefonoMovil = value
        End Set
    End Property
    Private m_TelefonoMovil As String



    <DataMember()>
    Public Property TelefonoFijo() As String
        Get
            Return m_TelefonoFijo
        End Get
        Set(value As String)
            m_TelefonoFijo = value
        End Set
    End Property
    Private m_TelefonoFijo As String


    <DataMember()>
    Public Property Email() As String
        Get
            Return m_Email
        End Get
        Set(value As String)
            m_Email = value
        End Set
    End Property
    Private m_Email As String


    <DataMember()>
    Public Property Ciudad() As String
        Get
            Return m_Ciudad
        End Get
        Set(value As String)
            m_Ciudad = value
        End Set
    End Property
    Private m_Ciudad As String

    <DataMember()>
    Public Property Sexo() As String
        Get
            Return m_Sexo
        End Get
        Set(value As String)
            m_Sexo = value
        End Set
    End Property
    Private m_Sexo As String

    <DataMember()>
    Public Property AnoDeNacimiento() As Integer
        Get
            Return m_AnoDeNacimiento
        End Get
        Set(value As Integer)
            m_AnoDeNacimiento = value
        End Set
    End Property
    Private m_AnoDeNacimiento As Integer

    <DataMember()>
    Public Property DiaDeNacimiento() As Integer
        Get
            Return m_DiaDeNacimiento
        End Get
        Set(value As Integer)
            m_DiaDeNacimiento = value
        End Set
    End Property
    Private m_DiaDeNacimiento As Integer


    <DataMember()>
    Public Property MesDeNacimiento() As Integer
        Get
            Return m_MesDeNacimiento
        End Get
        Set(value As Integer)
            m_MesDeNacimiento = value
        End Set
    End Property
    Private m_MesDeNacimiento As Integer


    <DataMember()>
    Public Property FechaDeNacimiento() As Nullable(Of DateTime)
        Get
            Return m_FechaDeNacimiento
        End Get
        Set(value As Nullable(Of DateTime))
            m_FechaDeNacimiento = value
        End Set
    End Property
    Private m_FechaDeNacimiento As Nullable(Of DateTime)

    <DataMember()>
    Public Property ClaveAPP() As String
        Get
            Return m_ClaveAPP
        End Get
        Set(value As String)
            m_ClaveAPP = value
        End Set
    End Property
    Private m_ClaveAPP As String

    <DataMember()>
    Public Property TipoAlta() As String
        Get
            Return m_TipoAlta
        End Get
        Set(value As String)
            m_TipoAlta = value
        End Set
    End Property
    Private m_TipoAlta As String

    <DataMember()>
    Public Property Provincia() As String
        Get
            Return m_Provincia
        End Get
        Set(value As String)
            m_Provincia = value
        End Set
    End Property
    Private m_Provincia As String

    <DataMember()>
    Public Property Poblacion() As String
        Get
            Return m_Poblacion
        End Get
        Set(value As String)
            m_Poblacion = value
        End Set
    End Property
    Private m_Poblacion As String

    <DataMember()>
    Public Property CodPostal() As String
        Get
            Return m_CodPostal
        End Get
        Set(value As String)
            m_CodPostal = value
        End Set
    End Property
    Private m_CodPostal As String

    <DataMember()>
    Public Property MotivoNoAPP() As String
        Get
            Return m_MotivoNoAPP
        End Get
        Set(value As String)
            m_MotivoNoAPP = value
        End Set
    End Property
    Private m_MotivoNoAPP As String

    <DataMember()>
    Public Property IBAN() As String
        Get
            Return m_IBAN
        End Get
        Set(value As String)
            m_IBAN = value
        End Set
    End Property
    Private m_IBAN As String

    <DataMember()>
    Public Property Hijo As Boolean

    <DataMember()>
    Public Property ContadorPadre As Integer



    <DataMember()>
    Public Property Direccion As String

    <DataMember()>
    Public Property EstadoCivil As String

    <DataMember()>
    Public Property Nacionalidad As String

    <DataMember()>
    Public Property Profesion As String

    <DataMember()>
    Public Property ProfesionConyuge As String

    <DataMember()>
    Public Property Especialidad As String

    <DataMember()>
    Public Property SectorEmpresa As String

    <DataMember()>
    Public Property NivelEstudios As String

    <DataMember()>
    Public Property ResponsableDeLaCompra As String

    <DataMember()>
    Public Property ComoNosHasConocido As String

    <DataMember()>
    Public Property PersonasEnElHogar As Integer

    <DataMember()>
    Public Property ComprasPorInternet As Boolean


    <DataMember()>
    Public Property OtroPanelConsumidores As Boolean

    <DataMember()>
    Public Property AnimalesDomesticos As List(Of String)

    <DataMember()>
    Public Property EstablecimientosDeCompra As List(Of String)

    <DataMember()>
    Public Property PersonasTrabajan As Integer

    <DataMember()>
    Public Property IngresosFamiliares As Integer

    <DataMember()>
    Public Property InfoHijos As List(Of clInfoHijo)

    <DataMember()>
    Public Property Alergias2 As List(Of clAlergias)

    <DataMember()>
    Public Property PersonasConviven As List(Of clPersonasConviven)

    <DataMember()>
    Public Property ProductosPorcentajes As List(Of clProductosPorcentajes)

    <DataMember()>
    Public Property HorariosDisponibles As List(Of clHorariosDisponibles)

    <DataMember()>
    Public Property SoloEstudiosOnLine As Boolean


    <DataMember()>
    Public Property Online As Boolean

    <DataMember()>
    Public Property Presencial As Boolean

    <DataMember()>
    Public Property Domicilio As Boolean
End Class

<DataContract()>
Public Class clInfoConversacionChat

    <DataMember()>
    Public Property ContadorConsumidor As Integer

    <DataMember()>
    Public Property NombreConsumidor As String




End Class
<DataContract()>
Public Class clProductosCosmetica

    Sub New()

    End Sub

    Sub New(pContador As Integer, pCuantos As String, pTexto As String)
        Contador = pContador
        Cuantos = pCuantos
        Texto = pTexto
    End Sub

    <DataMember()>
    Public Property Texto As String

    <DataMember()>
    Public Property Contador As Integer

    <DataMember()>
    Public Property Cuantos As Integer


End Class
<DataContract()>
Public Class clAlergias

    Sub New()

    End Sub

    Sub New(pContador As Integer, pDescripcion As String)
        Contador = pContador
        Descripcion = pDescripcion
    End Sub

    <DataMember()>
    Public Property Alergia As String

    <DataMember()>
    Public Property Contador As Integer

    <DataMember()>
    Public Property LlevaDescripcion As Boolean

    <DataMember()>
    Public Property Descripcion As String

End Class

<DataContract()>
Public Class clPersonasConviven

    Sub New()

    End Sub

    Sub New(pContador As Integer, pCuantos As String, pTexto As String)
        Contador = pContador
        Cuantos = pCuantos
        Texto = pTexto
    End Sub

    <DataMember()>
    Public Property Texto As String

    <DataMember()>
    Public Property Contador As Integer

    <DataMember()>
    Public Property Cuantos As Integer


End Class

<DataContract()>
Public Class clHorariosDisponibles

    Sub New()

    End Sub
    Sub New(pContador As Integer)
        Contador = pContador

    End Sub

    <DataMember()>
    Public Property Contador As Integer

    <DataMember()>
    Public Property Texto As String
End Class

<DataContract()>
Public Class clProductosPorcentajes

    Sub New()

    End Sub

    Sub New(pContador As Integer, pCuantos As String, pTexto As String)
        Contador = pContador
        Cuantos = pCuantos
        Texto = pTexto
    End Sub

    <DataMember()>
    Public Property Texto As String

    <DataMember()>
    Public Property Contador As Integer

    <DataMember()>
    Public Property Cuantos As Integer


End Class

<DataContract()>
Public Class clIngresosFamiliares


    <DataMember()>
    Public Property Texto As String

    <DataMember()>
    Public Property Contador As Integer



End Class

<DataContract()>
Public Class clDatosEncuestas


    <DataMember()>
    Public Property IdEncuesta As Integer

    <DataMember()>
    Public Property CuantosProductos As Integer

    <DataMember()>
    Public Property TituloEncuesta As String

    <DataMember()>
    Public Property EnlaceEncuesta As String

    <DataMember()>
    Public Property IdSurveyMonkey As Integer

    <DataMember()>
    Public Property EAN As String

    <DataMember()>
    Public Property DescripcionProducto As String

    <DataMember()>
    Public Property UrlImagenProducto As String

    <DataMember()>
    Public Property NombreProducto As String

    <DataMember()>
    Public Property Escanear As Boolean

    <DataMember()>
    Public Property EscaneoObligatorio As Boolean

    <DataMember()>
    Public Property Enlace As String

End Class

<DataContract()>
Public Class clDatosAPP


    <DataMember()>
    Public Property Version As String

    <DataMember()>
    Public Property ObligaSalir As Boolean

    <DataMember()>
    Public Property Plataforma As String


End Class

<DataContract()>
Public Class clDatosProductosAConsumer


    <DataMember()>
    Public Property EAN As String

    <DataMember()>
    Public Property Descripcion As String

    <DataMember()>
    Public Property UrlFoto As String

    <DataMember()>
    Public Property Nombre As String


End Class

<DataContract()>
Public Class clRespuestasAudios

    <DataMember()>
    Public Property IdAudio As Integer

    <DataMember()>
    Public Property Texto As String

End Class


<DataContract()>
Public Class clAudios

    <DataMember()>
    Public Property Id As Integer

    <DataMember()>
    Public Property Texto As String

    <DataMember()>
    Public Property Producto As String

    <DataMember()>
    Public Property Titulo As String

    <DataMember()>
    Public Property Enviado As Boolean

    <DataMember()>
    Public Property DuracionMaxima As Integer

    <DataMember()>
    Public Property Posicion As Integer
End Class

<DataContract()>
Public Class clEstudios

    <DataMember()>
    Public Property Audios As List(Of clAudios)


    <DataMember()>
    Public Property TextoUltimaFecha As String

    <DataMember()>
    Public Property ComunidadOnLine As String

    <DataMember()>
    Public Property Hombre As Boolean

    <DataMember()>
    Public Property IBAN As Boolean


    <DataMember()>
    Public Property ContadorConsumidor As Integer

    <DataMember()>
    Public Property ContadorEstudio As Integer

    <DataMember()>
    Public Property Clasificacion As String

    <DataMember()>
    Public Property Hijo As Boolean

    <DataMember()>
    Public Property NombreHijo As String

    <DataMember()>
    Public Property Inscripcion As String

    <DataMember()>
    Public Property Estado As String

    <DataMember()>
    Public Property TituloEstudio As String

    <DataMember()>
    Public Property Enlace As String

    <DataMember()>
    Public Property Cerrado As String

    <DataMember()>
    Public Property Direccion As String

    <DataMember()>
    Public Property Telefono As String

    <DataMember()>
    Public Property Remuneracion As Double

    <DataMember()>
    Public Property Ciudad As String

    <DataMember()>
    Public Property Minutos As Integer

    <DataMember()>
    Public Property EstudioRealizado As Boolean

    <DataMember()>
    Public Property Cancelacion As Boolean

    <DataMember()>
    Public Property Falta As Boolean

    <DataMember()>
    Public Property Longitud As Double

    <DataMember()>
    Public Property Latitud As Double

    <DataMember()>
    Public Property strFechaEstudio As String

    <DataMember()>
    Public Property FechaEstudio() As Nullable(Of DateTime)
        Get
            Return m_FechaEstudio
        End Get
        Set(value As Nullable(Of DateTime))
            m_FechaEstudio = value
        End Set
    End Property
    Private m_FechaEstudio As Nullable(Of DateTime)

End Class

<DataContract()>
Public Class clEstudioDetalle

    <DataMember()>
    Public Property Sesiones As Integer


    <DataMember()>
    Public Property Clave As String

    <DataMember()>
    Public Property Fecha As String

    <DataMember()>
    Public Property Hora As String

    <DataMember()>
    Public Property Disponible As Integer

    <DataMember()>
    Public Property ContadorEstudio As Integer

    <DataMember()>
    Public Property InscritoEnEstaSesion As Boolean

    <DataMember()>
    Public Property EnReserva As Boolean

End Class

<DataContract()>
Public Class clEstudio

    <DataMember()>
    Public Property Contador As Integer

    <DataMember()>
    Public Property CodigoSIG As String

    <DataMember()>
    Public Property Fecha As Nullable(Of DateTime)

    <DataMember()>
    Public Property Ciudad As String

    <DataMember()>
    Public Property Producto As String

    <DataMember()>
    Public Property FechaPublicacion As Nullable(Of DateTime)

    <DataMember()>
    Public Property FechaFinPublicacion As Nullable(Of DateTime)

    <DataMember()>
    Public Property Minutos As Integer

    <DataMember()>
    Public Property Remuneracion As Double

    <DataMember()>
    Public Property IncluirTextoPredeterminado As Boolean

End Class

<DataContract()>
Public Class clDatosValidacion

    <DataMember()>
    Public Property Id As Integer

    <DataMember()>
    Public Property Mensaje As String

    <DataMember()>
    Public Property NombreUsuario As String

    <DataMember()>
    Public Property GrupoPermisos As String

    <DataMember()>
    Public Property Token As String

    <DataMember()>
    Public Property NombreEmpresa As String
End Class

<DataContract()>
Public Class clDatosControl

    <DataMember()>
    Public Descripcion As String

    <DataMember()>
    Public DesdeDonde As String

    <DataMember()>
    Public Dispositivo As String

    Public Fecha As Date

    <DataMember()>
    Public Property strFecha As String
        Get
            Return Fecha.ToString("MM/dd/yyyy HH:mm:ss")
        End Get

        Set(ByVal value As String)
            If value = "" Then
                'Fecha = DateTime.ParseExact(value, "yyyyMMdd", Globalization.CultureInfo.InvariantCulture)
                Fecha = Nothing
            Else
                Fecha = DateTime.ParseExact(value, "MM/dd/yyyy HH:mm:ss", Globalization.CultureInfo.InvariantCulture)
            End If

        End Set
    End Property


End Class

