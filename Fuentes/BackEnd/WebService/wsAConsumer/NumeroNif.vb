Imports System.Text.RegularExpressions

' 
' * NumeroNif.cs
' * Servicios de validación de los números NIF
' * 
' * älskare, Ene/11
' 

''' <summary>
''' Representa un número. En la clase se desglosan las distintas opciones que se puedan
''' encontrar
''' </summary>
Public Class NumeroNIF
    ''' <summary>
    ''' Tipos de Códigos.
    ''' </summary>
    ''' <remarks>Aunque actualmente no se utilice el término CIF, se usa en la enumeración
    ''' por comodidad</remarks>
    Private Enum TiposCodigosEnum
        NIF
        NIE
        CIF
        NINGUNO
    End Enum

    ' Número tal cual lo introduce el USUARIO
    Private str_numero As String
    Private TIPO As TiposCodigosEnum

    ''' <summary>
    ''' Parte de Nif: En caso de ser un Nif intracomunitario, permite obtener el cógido del país
    ''' </summary>
    Public Property CodigoIntracomunitario() As String
        Get
            Return m_CodigoIntracomunitario
        End Get
        Friend Set(value As String)
            m_CodigoIntracomunitario = value
        End Set
    End Property
    Private m_CodigoIntracomunitario As String
    Friend Property EsIntraComunitario() As Boolean
        Get
            Return m_EsIntraComunitario

        End Get
        Set(value As Boolean)
            m_EsIntraComunitario = value
        End Set
    End Property
    Private m_EsIntraComunitario As Boolean

    ''' <summary>
    ''' Parte de Nif: Letra inicial del Nif, en caso de tenerla
    ''' </summary>
    Public Property LetraInicial() As String
        Get
            Return m_LetraInicial
        End Get
        Friend Set(value As String)
            m_LetraInicial = value
        End Set
    End Property
    Private m_LetraInicial As String

    ''' <summary>
    ''' Parte de Nif: Bloque numérico del NIF. En el caso de un NIF de persona física,
    ''' corresponderá al DNI
    ''' </summary>
    Public Property NUMERO() As Integer
        Get
            Return m_Numero
        End Get
        Friend Set(value As Integer)
            m_Numero = value
        End Set
    End Property
    Private m_Numero As Integer

    ''' <summary>
    ''' Parte de Nif: Dígito de control. Puede ser número o letra
    ''' </summary>
    Public Property DigitoControl() As String
        Get
            Return m_DigitoControl
        End Get
        Friend Set(value As String)
            m_DigitoControl = value
        End Set
    End Property
    Private m_DigitoControl As String


    Public Property LetraBuena() As String
        Get
            Return m_LetraBuena
        End Get
        Friend Set(value As String)
            m_LetraBuena = value
        End Set
    End Property
    Private m_LetraBuena As String

    ''' <summary>
    ''' Valor que representa si el Nif introducido es correcto
    ''' </summary>
    Public Property EsCorrecto() As Boolean
        Get
            Return m_EsCorrecto
        End Get
        Friend Set(value As Boolean)
            m_EsCorrecto = value
        End Set
    End Property
    Private m_EsCorrecto As Boolean

    ''' <summary>
    ''' Cadena que representa el TIPO de Nif comprobado:
    '''     - NIF : Número de identificación fiscal de persona física
    '''     - NIE : Número de identificación fiscal extranjería
    '''     - CIF : Código de identificación fiscal (Entidad jurídica)
    ''' </summary>
    Public ReadOnly Property TipoNif() As String
        Get
            Return TIPO.ToString()
        End Get
    End Property

    ''' <summary>
    ''' Constructor. Al instanciar la clase se realizan todos los cálculos
    ''' </summary>
    ''' <param name="str_numero">Cadena de 9 u 11 caracteres que contiene el DNI/NIF
    ''' tal cual lo ha introducido el USUARIO para su verificación</param>
    Sub New(str_numero As String, Optional VacioEsValido As Boolean = True)
        ' Se eliminan los carácteres sobrantes
        If str_numero.Trim = GL_VACIO Then
            If VacioEsValido Then
                Me.EsCorrecto = True
            Else
                Me.EsCorrecto = False
            End If

            Exit Sub
        End If

        Dim NosVale As Boolean = True 'Hasta que se demuestre lo contrario

        str_numero = EliminaCaracteres(str_numero)

        ' Todo en maýusculas
        str_numero = str_numero.ToUpper()

        Dim PrimerCaracter As String

        PrimerCaracter = str_numero.Substring(0, 1).ToString()

        Select Case PrimerCaracter
            Case "X"
                NUMERO = str_numero.Substring(1, 8)
                If Len(str_numero) <> 10 Then
                    NosVale = False
                End If
            Case "Y"
                NUMERO = 1 + str_numero.Substring(1, 7)
                If Len(str_numero) <> 9 Then
                    NosVale = False
                End If
            Case "Z"
                NUMERO = 2 + str_numero.Substring(1, 6)
                If Len(str_numero) <> 8 Then
                    NosVale = False
                End If

            Case Else
                If Len(str_numero) <> 9 AndAlso Len(str_numero) <> 11 Then  'NIF,CIF  o  INTRACOMUNITARIO ESB98123456
                    If Not (Len(str_numero) = 8 AndAlso IsNumeric(str_numero)) Then
                        NosVale = False
                    End If
                End If


        End Select



        ' Comprobación básica de la cadena introducida por el USUARIO



        'If str_numero.Length <> 9 AndAlso str_numero.Length <> 11 AndAlso (str_numero.Length = 10 And str_numero.Substring(0, 1).ToString.ToUpper <> "X") Then
        '    'Throw New ArgumentException("El NIF no tiene un número de caracteres válidos")
        '    Me.EsCorrecto = False
        '    Exit Sub
        'End If
        If Not NosVale Then
            'Throw New ArgumentException("El NIF no tiene un número de caracteres válidos")
            Me.EsCorrecto = False
            Exit Sub
        End If
        Me.str_numero = str_numero
        Desglosa()

        Select Case TIPO
            Case TiposCodigosEnum.NIF, TiposCodigosEnum.NIE
                Me.EsCorrecto = CompruebaNif()
                Exit Select
            Case TiposCodigosEnum.CIF
                Me.EsCorrecto = CompruebaCif()
                Exit Select
            Case TiposCodigosEnum.NINGUNO
                Me.EsCorrecto = False
                Exit Select
        End Select
    End Sub

#Region "Preparación del número (desglose)"

    ''' <summary>
    ''' Realiza un desglose del número introducido por el USUARIO en las propiedades
    ''' de la clase
    ''' </summary>
    Private Sub Desglosa()
        Dim n As Int32
        Select Case str_numero.Length
            Case 11
                ' Nif Intracomunitario
                EsIntraComunitario = True
                CodigoIntracomunitario = str_numero.Substring(0, 2)
                LetraInicial = str_numero.Substring(2, 1)
                Int32.TryParse(str_numero.Substring(3, 7), n)
                DigitoControl = str_numero.Substring(10, 1)
                TIPO = GetTipoDocumento(LetraInicial(0))
            Case 10
                ' NIE Viejo, empieza por X
                TIPO = GetTipoDocumento(str_numero(0))
                EsIntraComunitario = False
                'If TIPO = TiposCodigosEnum.NIF Then
                '    LetraInicial = String.Empty
                '    Int32.TryParse(str_numero.Substring(0, 8), n)
                'Else
                LetraInicial = str_numero.Substring(0, 1)
                Int32.TryParse(str_numero.Substring(1, 8), n)
                ' End If
                DigitoControl = str_numero.Substring(9, 1)
            Case 8
                If IsNumeric(str_numero) Then
                    TIPO = TiposCodigosEnum.NIF
                    EsIntraComunitario = False
                    LetraInicial = String.Empty
                    DigitoControl = String.Empty
                    LetraInicial = String.Empty
                    Int32.TryParse(str_numero.Substring(0, 8), n)
                End If


            Case Else
                ' Nif español o NIE nuevo, empieza por Y o Z
                TIPO = GetTipoDocumento(str_numero(0))
                EsIntraComunitario = False
                If TIPO = TiposCodigosEnum.NIE Then
                    If str_numero.Substring(0, 1).ToString() = "Y" Then
                        str_numero = 1 & str_numero.Substring(1, 8)
                    End If

                    If str_numero.Substring(0, 1).ToString() = "Z" Then
                        str_numero = 2 & str_numero.Substring(1, 8)
                    End If

                    TIPO = TiposCodigosEnum.NIF
                End If

                If TIPO = TiposCodigosEnum.NINGUNO Then
                    NUMERO = 0
                    Exit Sub
                End If

                If TIPO = TiposCodigosEnum.NIF Then
                    LetraInicial = String.Empty
                    Int32.TryParse(str_numero.Substring(0, 8), n)
                Else
                    LetraInicial = str_numero.Substring(0, 1)
                    Int32.TryParse(str_numero.Substring(1, 7), n)
                End If
                DigitoControl = str_numero.Substring(8, 1)
        End Select


        NUMERO = n
    End Sub

    ''' <summary>
    ''' En base al primer carácter del código, se obtiene el TIPO de DOCUMENTO que se intenta
    ''' comprobar
    ''' </summary>
    ''' <param name="letra">Primer carácter del número pasado</param>
    ''' <returns>TIPO de DOCUMENTO</returns>
    Private Function GetTipoDocumento(letra As Char) As TiposCodigosEnum
        Dim regexNumeros As New Regex("[0-9]")
        If regexNumeros.IsMatch(letra.ToString()) Then
            Return TiposCodigosEnum.NIF
        End If

        Dim regexLetrasNIE As New Regex("[XYZ]")
        If regexLetrasNIE.IsMatch(letra.ToString()) Then
            Return TiposCodigosEnum.NIE
        End If

        Dim regexLetrasCIF As New Regex("[ABCDEFGHJPQRSUVNW]")
        If regexLetrasCIF.IsMatch(letra.ToString()) Then
            Return TiposCodigosEnum.CIF
        End If

        Return TiposCodigosEnum.NINGUNO

    End Function



    ''' <summary>
    ''' Eliminación de todos los carácteres no numéricos o de texto de la cadena
    ''' </summary>
    ''' <param name="str_numero">Número tal cual lo escribe el USUARIO</param>
    ''' <returns>Cadena de 9 u 11 carácteres sin signos</returns>
    Private Function EliminaCaracteres(str_numero As String) As String
        ' Todos los carácteres que no sean números o letras
        Dim caracteres As String = "[^\w]"
        Dim regex As New Regex(caracteres)
        Return regex.Replace(str_numero, GL_VACIO)
    End Function

#End Region

#Region "Cálculos"

    Private Function CompruebaNif() As Boolean

        Return DigitoControl = GetLetraNif()
    End Function

    ''' <summary>
    ''' Cálculos para la comprobación del Cif (Entidad jurídica)
    ''' </summary>
    Private Function CompruebaCif() As Boolean
        Dim letrasCodigo As String() = {"J", "A", "B", "C", "D", "E", _
         "F", "G", "H", "I"}

        Dim n As String = NUMERO.ToString("0000000")
        Dim sumaPares As Int32 = 0
        Dim sumaImpares As Int32 = 0
        Dim sumaTotal As Int32 = 0
        Dim i As Int32 = 0
        Dim retVal As Boolean = False

        ' Recorrido por todos los dígitos del número
        For i = 0 To n.Length - 1
            Dim aux As Int32
            Int32.TryParse(n(i).ToString(), aux)

            If (i + 1) Mod 2 = 0 Then
                ' Si es una posición par, se suman los dígitos
                sumaPares += aux
            Else
                ' Si es una posición impar, se multiplican los dígitos por 2 
                aux = aux * 2

                ' se suman los dígitos de la suma
                sumaImpares += SumaDigitos(aux)
            End If
        Next
        ' Se suman los resultados de los números pares e impares
        sumaTotal += sumaPares + sumaImpares

        ' Se obtiene el dígito de las UNIDADES
        Dim UNIDADES As Int32 = sumaTotal Mod 10

        ' Si las UNIDADES son distintas de 0, se restan de 10
        If UNIDADES <> 0 Then
            UNIDADES = 10 - UNIDADES
        End If

        Select Case LetraInicial
            ' Sólo números
            Case "A", "B", "E", "H"
                retVal = DigitoControl = UNIDADES.ToString()
                Exit Select

                ' Sólo letras
            Case "K", "P", "Q", "S"
                retVal = DigitoControl = letrasCodigo(UNIDADES)
                Exit Select
            Case Else

                retVal = (DigitoControl = UNIDADES.ToString()) OrElse (DigitoControl = letrasCodigo(UNIDADES))
                Exit Select
        End Select

        LetraBuena = retVal
        Return retVal

    End Function

    ''' <summary>
    ''' Obtiene la suma de todos los dígitos
    ''' </summary>
    ''' <returns>de 23, devuelve la suma de 2 + 3</returns>
    Private Function SumaDigitos(digitos As Int32) As Int32
        Dim sNumero As String = digitos.ToString()
        Dim suma As Int32 = 0

        For i As Int32 = 0 To sNumero.Length - 1
            Dim aux As Int32
            Int32.TryParse(sNumero(i).ToString(), aux)
            suma += aux
        Next
        Return suma
    End Function

    ''' <summary>
    ''' Obtiene la letra correspondiente al Dni
    ''' </summary>
    Private Function GetLetraNif() As String
        Dim indice As Integer = NUMERO Mod 23
        LetraBuena = "TRWAGMYFPDXBNJZSQVHLCKET"(indice).ToString()
        Return "TRWAGMYFPDXBNJZSQVHLCKET"(indice).ToString()
    End Function

    ''' <summary>
    ''' Obtiene una cadena con el número de identificación completo
    ''' </summary>
    Public Overrides Function ToString() As String
        Dim nif As String
        Dim formato As String = "{0:0000000}"

        If TIPO = TiposCodigosEnum.CIF AndAlso LetraInicial.Trim = GL_VACIO Then
            formato = "{0:00000000}"
        End If
        If TIPO = TiposCodigosEnum.NIF Then
            formato = "{0:00000000}"
        End If

        nif = If(EsIntraComunitario, CodigoIntracomunitario, Convert.ToString(String.Empty + LetraInicial & String.Format(formato, NUMERO)) & DigitoControl)
        Return nif
    End Function

#End Region

    ''' <summary>
    ''' Comprobación de un número de identificación fiscal español
    ''' </summary>
    ''' <param name="str_numero">NUMERO a analizar</param>
    ''' <returns>Instancia de <see cref="NumeroNif"/> con los datos del número.
    ''' Destacable la propiedad <seealso cref="NumeroNif.EsCorrecto"/>, que contiene la verificación
    ''' </returns>
    Public Shared Function CompruebaNif(str_numero As String, Optional VacioEsValido As Boolean = True) As NumeroNIF
        Return New NumeroNIF(str_numero, VacioEsValido)
    End Function


End Class
