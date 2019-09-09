
'JCB 11/10/12
'CAMBIOS v. AÑADIDA LA FUNCION IMPORTAR EN LA CLASE CLACTUALIZCIONES
'De esta manera, desde la aplicación, rellenamos los tabs correspondiente y luego hacemos tab.insertar y listo.

Imports System.Data.SqlClient
Imports System.Data
Imports System


'Clase para manejar las Bases de Datos
Public Class BaseDatos

    Public cn As New SqlConnection
    Public ds As New DataSet
    Public dt As New DataTable
    Public cmd As New SqlCommand

    Public daa() As SqlDataAdapter
    Public cbb() As SqlCommandBuilder

    Private CadConexion As String

    Sub New(Optional ByVal NumeroCadena As Integer = 0)
        Select Case NumeroCadena
            Case 0
                If clVariables.CadenaConexion = String.Empty Then
                    clVariables.CadenaConexion = ConfigurationManager.ConnectionStrings("ConexionBD").ConnectionString
                End If
                CadConexion = clVariables.CadenaConexion
            Case 1
                CadConexion = clVariables.CadenaConexion1
            Case 2
                CadConexion = clVariables.CadenaConexion2
            Case 3
                CadConexion = clVariables.CadenaConexion3
            Case 4
                CadConexion = clVariables.CadenaConexion4
            Case 5
                CadConexion = clVariables.CadenaConexion5
        End Select


    End Sub

    Public Sub GenerarCadenaConexion(Optional CerrarAlFinal As Boolean = True)
        'Dim GL_Servidor As String = System.Net.Dns.GetHostEntry("LOCALHOST").HostName & "\SQLEXPRESS"
        'Dim GL_BaseDatos As String
        'cn.ConnectionString = "Data Source=" & GL_Servidor & ";Initial Catalog=" & GL_BaseDatos & ";Integrated Security=True"
        If CerrarAlFinal AndAlso cn.State <> ConnectionState.Closed Then
            CerrarBD()
        End If

        If cn.State <> ConnectionState.Open Then
            cn.ConnectionString = CadConexion
        End If


    End Sub

    Public Sub AbrirBD()
        If cn.State <> ConnectionState.Closed Then
            CerrarBD()
        End If
        cn.Open()
    End Sub

    Public Sub CerrarBD()
        If cn.State <> ConnectionState.Closed Then
            cn.Close()
        End If
        Try
            SqlConnection.ClearPool(cn)
        Catch ex As Exception

        End Try
    End Sub

    Public Sub LlenarAdapter(ByVal Sel As String, ByVal Indice As Integer, Optional ByVal GenerarCommandsDinamicos As Boolean = False)
        ReDim Preserve daa(Indice)
        ReDim Preserve cbb(Indice)

        daa(Indice) = New SqlDataAdapter(Sel, cn)
        cbb(Indice) = New SqlCommandBuilder(daa(Indice))
        Try
            If GenerarCommandsDinamicos Then
                daa(Indice).DeleteCommand = cbb(Indice).GetDeleteCommand.Clone
                daa(Indice).InsertCommand = cbb(Indice).GetInsertCommand.Clone
                daa(Indice).UpdateCommand = cbb(Indice).GetUpdateCommand.Clone
            End If
        Catch ex As Exception

        End Try


    End Sub

    'Funcion SobreCargada Para utilizar un DataSet de fuera o el de la clase
    Public Sub LlenarDataSet(ByVal Sel As String, ByVal Tabla As String, Optional ByVal GenerarCommandsDinamicos As Boolean = False, Optional LlenarEsquema As Boolean = True, Optional ValoresPorDefecto As Boolean = False, Optional AbrirYCerrarBD As Boolean = True)

        For i = 0 To ds.Tables.Count - 1
            If ds.Tables(i).TableName.ToUpper = Tabla.ToUpper Then
                ds.Tables(i).Clear()
                Exit For
            End If
        Next

        Dim Indice As Integer
        '      ds.Clear()
        ' ds.Relations.Clear()
        GenerarCadenaConexion()
        Indice = ds.Tables.Count
        LlenarAdapter(Sel, Indice, GenerarCommandsDinamicos)
        If AbrirYCerrarBD Then
            AbrirBD()
        End If

        ds.EnforceConstraints = True
        ds.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
        If LlenarEsquema Then
            daa(Indice).FillSchema(ds, SchemaType.Source, Tabla)
        End If

        daa(Indice).Fill(ds, Tabla)
        If AbrirYCerrarBD Then
            CerrarBD()
        End If

        If ValoresPorDefecto Then
            PonerValoresPorDefecto(ds, Tabla)
        End If


    End Sub
    Private Sub PonerValoresPorDefecto(ByRef ds As DataSet, Tabla As String)


        Dim dtr As SqlDataReader
        Dim bdCol As New BaseDatos
        Dim Sel As String

        Sel = " SELECT  C.name as Columna , A.Name as Tipo  FROM sys.TABLES T INNER JOIN sys.COLUMNS C ON T.OBJECT_ID = C.OBJECT_ID " & _
               " INNER JOIN sys.types A ON C.system_type_id = A.system_type_id AND C.user_type_id=A.user_type_id" & _
               " WHERE T.NAME = '" & Tabla & "'"
        dtr = bdCol.ExecuteReader(Sel)

        If dtr.HasRows Then
            While dtr.Read
                For Each col As DataColumn In ds.Tables(Tabla).Columns
                    If col.ColumnName.ToUpper = dtr("Columna").ToString.ToUpper Then
                        If Not col.AutoIncrement Then
                            Try


                                Select Case dtr("Tipo").ToString.ToUpper

                                    Case "VARCHAR"
                                        col.DefaultValue = ""
                                    Case "BIT"
                                        col.DefaultValue = False
                                    Case "INT"
                                        col.DefaultValue = 0
                                    Case "FLOAT"
                                        col.DefaultValue = 0
                                    Case "DATETIME"
                                        col.DefaultValue = DBNull.Value
                                    Case Else
                                        Try
                                            col.DefaultValue = ""
                                        Catch ex As Exception

                                        End Try
                                End Select
                            Catch ex As Exception

                            End Try
                        End If

                        Exit For
                    End If
                Next
            End While
        End If
        bdCol.CerrarBD()

    End Sub
    'Public Sub LlenarDataSet(ByVal Sel As String, ByVal Tabla As String, ByRef dsPasado As DataSet)

    '    Dim Indice As Integer
    '    '**************debe clear??????????????????
    '    'dsPasado.Clear()
    '    'dsPasado.Relations.Clear()
    '    GenerarCadenaConexion()
    '    Indice = dsPasado.Tables.Count
    '    LlenarAdapter(Sel, Indice)
    '    AbrirBD()
    '    dsPasado.EnforceConstraints = False
    '    daa(Indice).FillSchema(dsPasado, SchemaType.Source, Tabla)
    '    daa(Indice).Fill(dsPasado, Tabla)
    '    CerrarBD()

    'End Sub

    Public Sub ActualizarCambios(ByVal Tabla As String, ByRef dsPasado As DataSet, Optional RefrescarDatos As Boolean = False)

        'Utilizando el DataSet Externo
        Dim Indice As Integer

        For i = 0 To dsPasado.Tables.Count - 1
            If dsPasado.Tables(i).TableName.ToUpper = Tabla.ToUpper Then
                Indice = i
                Exit For
            End If
        Next
        daa(Indice).Update(dsPasado.Tables(Tabla))
        If RefrescarDatos Then
            ds.Clear()
            daa(Indice).Fill(ds, Tabla)
        End If

    End Sub
    Public Sub ActualizarCambios(ByVal Tabla As String)
        'Utilizando el DataSet de la clase (ds)
        Dim Indice As Integer

        For i = 0 To ds.Tables.Count - 1
            If ds.Tables(i).TableName.ToUpper = Tabla.ToUpper Then
                Indice = i
                Exit For
            End If
        Next
        daa(Indice).Update(ds.Tables(Tabla))

    End Sub
    'Public Sub ActualizarCambios()
    '    'Sin DataSet, utilizando DataTable
    '    da.Update(dt)
    'End Sub

    Public Function ExecuteReader(ByVal Sel As String) As SqlDataReader

        GenerarCadenaConexion()
        cmd.CommandTimeout = 600
        cmd = New SqlCommand(Sel, cn)
        cmd.CommandTimeout = 600
        cmd.Connection.Open()
        Return cmd.ExecuteReader(CommandBehavior.CloseConnection)

    End Function
    Public Sub CerrarCommand()
        If cmd.Connection.State = ConnectionState.Open Then
            cmd.Connection.Close()
        End If
    End Sub
    Public Function Execute(ByVal Sel As String, Optional ByVal NonQuery As Boolean = True, Optional ByVal SiNuloNothingDevolver As String = "NULO", Optional CerrarAlFinal As Boolean = True) As Object

        Dim aff As Object

        GenerarCadenaConexion(CerrarAlFinal)
        cmd.CommandTimeout = 600
        cmd = New SqlCommand(Sel, cn)
        cmd.CommandTimeout = 600

        If cmd.Connection.State <> ConnectionState.Open Then
            cmd.Connection.Open()
        End If

        If NonQuery Then
            aff = cmd.ExecuteNonQuery
        Else
            aff = cmd.ExecuteScalar
        End If

        If CerrarAlFinal Then
            cmd.Connection.Close()
            CerrarBD()
        End If


        If aff Is DBNull.Value Or aff Is Nothing Then
            If SiNuloNothingDevolver = "NULO" Then
                Return aff
            Else
                Return SiNuloNothingDevolver
            End If
        Else
            Return aff
        End If

    End Function

End Class
Public MustInherit Class clActualizaciones

    Public Property Tabla As String
    Public Property Filtro As String
    Public Property Orden As String
    Public Property ConsultaAEjecutar As String


    Protected MustOverride Sub CargarDatos(ByRef dr As DataRow)


    'Public Sub Modificar(ByRef dsPasado As DataSet, ByVal Fila As Integer)

    '    AltaModificar(False, dsPasado, Fila)

    'End Sub




    Public Sub Modificar(ByRef dsPasado As DataSet, ByVal dr As DataRow)

        AltaModificar(False, dsPasado, dr)

    End Sub
    Public Sub Alta(ByRef dsPasado As DataSet)

        AltaModificar(True, dsPasado)

    End Sub
    Private Sub AltaModificar(ByVal Alta As Boolean, ByRef dsPasado As DataSet, Optional ByVal dr As DataRow = Nothing)

        Dim dt As New DataTable
        dt = dsPasado.Tables(Tabla)

        If Alta Then
            dr = dt.NewRow
        Else
            '     dr = dt.Rows(Fila)
            dr.BeginEdit()
        End If

        CargarDatos(dr)

        If Alta Then
            dt.Rows.Add(dr)
        Else
            dr.EndEdit()
        End If
    End Sub

    Public Sub Datos(bd As BaseDatos, Optional Sel As String = "", Optional NombreTabla As String = "", Optional ByVal GenerarCommandsDinamicos As Boolean = False, Optional NumeroCadena As Integer = 0, Optional LlenarEsquema As Boolean = True, Optional ValoresPorDefecto As Boolean = False, Optional AbrirYCerrarBD As Boolean = True)

        If NombreTabla = "" Then
            NombreTabla = Tabla
        End If
        LlenarDatos(bd, Sel, NombreTabla, GenerarCommandsDinamicos, NumeroCadena, LlenarEsquema, ValoresPorDefecto, AbrirYCerrarBD)

    End Sub
    Private Sub LlenarDatos(bd As BaseDatos, Optional Sel As String = "", Optional NombreTabla As String = "", Optional ByVal GenerarCommandsDinamicos As Boolean = False, Optional NumeroCadena As Integer = 0, Optional LlenarEsquema As Boolean = True, Optional ValoresPorDefecto As Boolean = False, Optional AbrirYCerrarBD As Boolean = True)

        If Sel = "" Then
            Sel = "SELECT * FROM " & NombreTabla & Filtro & Orden
        End If
        bd.LlenarDataSet(Sel, NombreTabla, GenerarCommandsDinamicos, LlenarEsquema, ValoresPorDefecto, AbrirYCerrarBD)

    End Sub


    Public Function Insertar(Optional NumeroCadena As Integer = 0) As Boolean

        Dim bd As New BaseDatos(NumeroCadena)
        Dim Sel As String = "SELECT TOP 0 * FROM " & Tabla
        bd.LlenarDataSet(Sel, Tabla)
        AltaModificar(True, bd.ds)


        Try
            bd.ActualizarCambios(Tabla, bd.ds)
            Return True
        Catch ex As SqlClient.SqlException


            Throw New Exception("Error al insertar.", ex)

            'If ex.Number = 2627 Then

            '    MsgBox(GL_ValorDuplicado)
            'Else
            '    MsgBox(ex.Message)
            'End If

            bd.ds.RejectChanges()
            Return False
        End Try


    End Function




    'Private Sub AltaModificar(ByVal Alta As Boolean, ByRef dsPasado As DataSet, Optional ByVal Fila As Integer = 0)

    '    Dim dt As DataTable
    '    Dim dr As DataRow
    '    dt = dsPasado.Tables(Tabla)

    '    If Alta Then
    '        dr = dt.NewRow
    '    Else
    '        dr = dt.Rows(Fila)
    '        dr.BeginEdit()
    '    End If

    '    CargarDatos(dr)

    '    If Alta Then
    '        dt.Rows.Add(dr)
    '    Else
    '        dr.EndEdit()
    '    End If
    'End Sub

    'Public Sub Borrar(ByRef dsPasado As DataSet, ByVal Fila As Integer)

    '    Dim dt As DataTable
    '    Dim dr As DataRow
    '    dt = dsPasado.Tables(Tabla)
    '    dr = dt.Rows(Fila)
    '    dr.Delete()

    'End Sub


    Public Sub Borrar(ByVal dr As DataRow)

        dr.Delete()

    End Sub



End Class
Public Class clVariables

    Public Shared UsuarioFTP As String
    Public Shared PassWordFTP As String
    Public Shared BaseDatosFTP As String
    Public Shared SoftwareFTP As String
    Public Shared RutaInicialFTP As String
    Public Shared RutaCompletaFTP As String

    Public Shared CadenaConexion As String
    Public Shared BaseDatos As String
    Public Shared ServidorSQL As String
    Public Shared UsuarioSQL As String
    Public Shared RutaServidor As String
    Public Shared PassWordUsuarioSQL As String

    Public Shared CadenaConexion1 As String
    Public Shared BaseDatos1 As String
    Public Shared ServidorSQL1 As String
    Public Shared UsuarioSQL1 As String
    Public Shared PassWordUsuarioSQL1 As String

    Public Shared CadenaConexion2 As String
    Public Shared BaseDatos2 As String
    Public Shared ServidorSQL2 As String
    Public Shared UsuarioSQL2 As String
    Public Shared PassWordUsuarioSQL2 As String

    Public Shared CadenaConexion3 As String
    Public Shared BaseDatos3 As String
    Public Shared ServidorSQL3 As String
    Public Shared UsuarioSQL3 As String
    Public Shared PassWordUsuarioSQL3 As String

    Public Shared CadenaConexion4 As String
    Public Shared BaseDatos4 As String
    Public Shared ServidorSQL4 As String
    Public Shared UsuarioSQL4 As String
    Public Shared PassWordUsuarioSQL4 As String

    Public Shared CadenaConexion5 As String
    Public Shared BaseDatos5 As String
    Public Shared ServidorSQL5 As String
    Public Shared UsuarioSQL5 As String
    Public Shared PassWordUsuarioSQL5 As String


End Class
Public Class clGenerales
    'Permite trabajar con consultas tanto de tipo ExecuteNonquery como con ExecuteScalar

    Public Shared Function Ejecutar(ByVal Sel As String, Optional ByVal NumeroCadena As Integer = 0) As Object
        Dim bd As New BaseDatos(NumeroCadena)

        Dim aff As Object
        aff = bd.Execute(Sel, False)
        bd.CerrarBD()
        If aff Is DBNull.Value Or aff Is Nothing Then
            Return 0
        Else
            Return aff
        End If

    End Function

    Public Shared Function General(ByVal Campo As String, ByVal Tabla As String, ByVal Instruccion As String, Optional ByVal Condicion As String = "", Optional ByVal NumeroCadena As Integer = 0) As Object
        Dim bd As New BaseDatos(NumeroCadena)
        Dim Sel As String
        Dim aff As Object

        If Condicion <> "" Then
            Condicion = Microsoft.VisualBasic.LTrim(Condicion)
            If Microsoft.VisualBasic.UCase(Microsoft.VisualBasic.Left(Condicion, 5)) <> "WHERE" Then
                Condicion = "WHERE " & Condicion
            End If
        End If

        Sel = "SELECT " & Instruccion & "(" & Campo & ") FROM " & Tabla & " " & Condicion

        aff = bd.Execute(Sel, False)

        bd.CerrarBD()

        If aff Is DBNull.Value Or aff Is Nothing Then
            Return 0
        Else
            Return aff
        End If



    End Function
    Public Shared Function Media(ByVal Campo As String, ByVal Tabla As String, Optional ByVal Condicion As String = "", Optional ByVal NumeroCadena As Integer = 0) As Double
        'Saca el valor máximo dado un campo y una tabla
        Return General(Campo, Tabla, "AVG", Condicion, NumeroCadena)
    End Function

    Public Shared Function Suma(ByVal Campo As String, ByVal Tabla As String, Optional ByVal Condicion As String = "", Optional ByVal NumeroCadena As Integer = 0) As Double
        'Saca el valor máximo dado un campo y una tabla
        Return General(Campo, Tabla, "SUM", Condicion, NumeroCadena)
    End Function
    Public Shared Function Maximo(ByVal Campo As String, ByVal Tabla As String, Optional ByVal Condicion As String = "", Optional ByVal NumeroCadena As Integer = 0) As Double
        'Saca el valor máximo dado un campo y una tabla
        Return General(Campo, Tabla, "MAX", Condicion, NumeroCadena)
    End Function

    Public Shared Function Minimo(ByVal Campo As String, ByVal Tabla As String, Optional ByVal Condicion As String = "", Optional ByVal NumeroCadena As Integer = 0) As Double
        'Saca el valor mínimo dado un campo y una tabla
        Return General(Campo, Tabla, "MIN", Condicion, NumeroCadena)
    End Function

    Public Shared Function Cuenta(ByVal Tabla As String, Optional ByVal Condicion As String = "", Optional ByVal NumeroCadena As Integer = 0) As Double
        'Cuenta el número de registros dada una tabla
        Return General("*", Tabla, "COUNT", Condicion, NumeroCadena)
    End Function

    Public Shared Function SiguienteRegistro(ByVal Campo As String, ByVal Tabla As String, Optional ByVal Condicion As String = "", Optional ByVal NumeroCadena As Integer = 0) As Double
        'Nos da el siguiente registro de una tabla, en el caso de que vayamos a dar de alta otro registro.
        'Trabaja con los campos que identifican los registros, deben ser númericos
        Return Maximo(Campo, Tabla, Condicion, NumeroCadena) + 1
    End Function
End Class




