
Imports System.Data.SqlClient
Imports System.Data
Imports System

Public Class ConsultasBaseDatos

    Public Shared Function DarBajaAltaCliente(Referencia As String, Tabla As String, Alta As Boolean, Optional ByVal NumeroCadena As Integer = 0) As Integer

        Dim Sel As String

        Dim AltaBaja As Integer
        If Alta Then
            AltaBaja = 0
        Else
            AltaBaja = 1
        End If

        Dim Campo As String
        Select Case Tabla.ToUpper
            Case "INMUEBLES"
                Campo = "Referencia"
            Case "CLIENTES"
                Campo = "Codigo"
            Case Else
                Return 0

        End Select
        Sel = "UPDATE " & Tabla & " SET Baja = " & AltaBaja & " WHERE " & Campo & " = '" & Referencia & "'"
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

    Public Shared Function InsertarObservacionesLlamadas(Referencia As String, Comercial As String, ByVal Texto As String, Optional ByVal NumeroCadena As Integer = 0) As Integer

        Dim Sel As String
        Sel = "INSERT INTO LlamadasPropietarios VALUES (" & clGenerales.SiguienteRegistro("Contador", "LlamadasPropietarios") & ", " & Referencia & ", " & " GETDATE(), '" & Comercial & "', '" & FuncionesGenerales.Funciones.pf_ReplaceComillas(Texto) & "')"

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

    Public Shared Function CrearDocumento(ByVal TablaDocumento As String, Optional ByVal NumeroCadena As Integer = 0) As Integer

        Dim Sel As String
        Sel = "EXEC sp_CrearDocumentoPorDefecto '" & TablaDocumento & "', " & DatosEmpresa.Codigo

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

    Public Shared Function ElimnarDocumento(ByVal TablaDocumento As String, Contador As Integer, Optional ByVal NumeroCadena As Integer = 0) As Integer

        Dim Sel As String
        Sel = "DELETE FROM " & TablaDocumento & " WHERE Contador = " & Contador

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

    Public Shared Function SiquienteLinea(ByVal TablaDocumentoDetalle As String, ContadorDocumento As Integer, Optional ByVal NumeroCadena As Integer = 0) As Integer

        Dim Sel As String
        Sel = "EXEC sp_SiguienteLinea '" & TablaDocumentoDetalle & "', " & ContadorDocumento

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

    Public Shared Function CambiarEstadoDocumento(ClienteEmpresa As String, ByVal TablaDocumento As String, ContadorDocumento As Integer, NuevoEstado As String, MotivoRechazo As String, DescripcionMotivoRechazo As String, Usuario As String, Optional ByVal NumeroCadena As Integer = 0) As Integer

        Dim Sel As String
        '  Sel = "EXEC sp_CambiarEstadoDocumento " & ContadorDocumento & ", '" & TablaDocumento & "', '" & NuevoEstado & "'"
        Sel = "INSERT INTO EstadoDocumentos VALUES ('" & ClienteEmpresa & "', '" & TablaDocumento & "', " & ContadorDocumento & ", '" & NuevoEstado & "', '" & FuncionesGenerales.Funciones.pf_ReplaceComillas(MotivoRechazo) & "' , '" & FuncionesGenerales.Funciones.pf_ReplaceComillas(DescripcionMotivoRechazo) & "', '" & Usuario & "',GETDATE())"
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

    'Public Shared Function CambiarEstadoDocumento(ByVal TablaDocumento As String, ContadorDocumento As Integer, NuevoEstado As String, Optional ByVal NumeroCadena As Integer = 0) As Integer

    '    Dim Sel As String
    '    Sel = "EXEC sp_CambiarEstadoDocumento " & ContadorDocumento & ", '" & TablaDocumento & "', '" & NuevoEstado & "'"

    '    Dim bd As New BaseDatos(NumeroCadena)

    '    Dim aff As Object
    '    aff = bd.Execute(Sel, False)
    '    bd.CerrarBD()
    '    If aff Is DBNull.Value Or aff Is Nothing Then
    '        Return 0
    '    Else
    '        Return aff
    '    End If

    'End Function

    Public Shared Function DuplicarDocumento(ContadorDocumento As Integer, ByVal TablaNueva As String, ByVal TablaVieja As String, Optional ByVal NumeroCadena As Integer = 0) As Integer

        Dim Sel As String
        Sel = "EXEC sp_DuplicarDocumento " & ContadorDocumento & ", '" & TablaNueva & "', '" & TablaVieja & "'"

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

    Public Shared Function ObtenerDatosArticulo(CodigoArticulo As String) As ArticulosCampos

        Dim Sel As String
        Dim bdBuscar As New BaseDatos
        Dim dtr As SqlDataReader

        Dim AC As New ArticulosCampos


        Sel = "SELECT Codigo, Nombre, PV, IVAPor, Familia, SubFamilia, Marca FROM Articulos WHERE Codigo = '" & FuncionesGenerales.Funciones.pf_ReplaceComillas(CodigoArticulo) & "'"
        dtr = bdBuscar.ExecuteReader(Sel)

        If dtr.HasRows Then
            While dtr.Read

                AC.CodigoArticulo = dtr("Codigo").ToString
                AC.Articulo = dtr("Nombre").ToString
                AC.Precio = dtr("PV")
                AC.IVAPor = dtr("IVAPor")
                AC.Familia = dtr("Familia").ToString
                AC.SubFamilia = dtr("SubFamilia").ToString
                AC.Marca = dtr("Marca").ToString
            End While
        Else

        End If
        dtr = Nothing

        Return AC

    End Function

    Public Shared Function ObtenerNombreEmpleadoDesdeCodigo(CodigoUsu As Integer) As String
        Dim Sel As String
        Sel = "SELECT Nombre FROM Empleados WHERE Codigo = " & CodigoUsu

        Dim bd As New BaseDatos

        Dim aff As Object
        aff = bd.Execute(Sel, False)
        bd.CerrarBD()
        If aff Is DBNull.Value Or aff Is Nothing Then
            Return 0
        Else
            Return aff
        End If
    End Function

    Public Shared Function InsertarUsuario(Usuario As String, Pass As String, Tipo As String, Empresa As Integer) As Integer

        Dim Sel As String
        Sel = "EXEC sp_CrearUsuario '" & FuncionesGenerales.Funciones.pf_ReplaceComillas(Usuario) & "', '" & FuncionesGenerales.Funciones.pf_ReplaceComillas(Pass) & "', '" & FuncionesGenerales.Funciones.pf_ReplaceComillas(Tipo) & "', " & Empresa

        Dim bd As New BaseDatos(1)

        Dim aff As Object
        aff = bd.Execute(Sel, False)
        bd.CerrarBD()
        If aff Is DBNull.Value Or aff Is Nothing Then
            Return 0
        Else
            Return aff
        End If

    End Function
    Public Shared Function InsertarUsuarioEmpresa(Usuario As String, CodigoEmpleado As Integer, CodigoEmpresa As Integer) As Integer

        Dim Sel As String
        Sel = "EXEC sp_CrearUsuarioEmpresas '" & FuncionesGenerales.Funciones.pf_ReplaceComillas(Usuario) & "', " & CodigoEmpleado & " , " & CodigoEmpresa

        Dim bd As New BaseDatos(1)

        Dim aff As Object
        aff = bd.Execute(Sel, False)
        bd.CerrarBD()
        If aff Is DBNull.Value Or aff Is Nothing Then
            Return 0
        Else
            Return aff
        End If

    End Function
    Public Shared Function ModificarUsuario(UsuarioAnterior As String, Usuario As String, Pass As String, Tipo As String) As Integer

        Dim Sel As String
        Sel = "EXEC sp_ModificarUsuario '" & FuncionesGenerales.Funciones.pf_ReplaceComillas(UsuarioAnterior) & "','" & FuncionesGenerales.Funciones.pf_ReplaceComillas(Usuario) & "', '" & FuncionesGenerales.Funciones.pf_ReplaceComillas(Pass) & "', '" & FuncionesGenerales.Funciones.pf_ReplaceComillas(Tipo) & "'"

        Dim bd As New BaseDatos(1)

        Dim aff As Object
        aff = bd.Execute(Sel, False)
        bd.CerrarBD()
        If aff Is DBNull.Value Or aff Is Nothing Then
            Return 0
        Else
            Return aff
        End If

    End Function


    Public Shared Function EliminarUsuario(CodigoEmpleado As Integer, CodigoEmpresa As Integer) As Integer

        Dim Sel As String
        Sel = "EXEC sp_EliminarUsuarioEmpresas " & CodigoEmpleado & ", " & CodigoEmpresa

        Dim bd As New BaseDatos(1)

        Dim aff As Object
        aff = bd.Execute(Sel, False)
        bd.CerrarBD()
        If aff Is DBNull.Value Or aff Is Nothing Then
            Return 0
        Else
            Return aff
        End If

    End Function
    Public Shared Function CambiarBajaUsuario(CodigoEmpleado As Integer, CodigoEmpresa As Integer, Baja As Integer) As Integer

        Dim Sel As String
        Sel = "EXEC sp_CambiarBajaUsuarioEmpresas " & CodigoEmpleado & ", " & CodigoEmpresa & ", " & Baja

        Dim bd As New BaseDatos(1)

        Dim aff As Object
        aff = bd.Execute(Sel, False)
        bd.CerrarBD()
        If aff Is DBNull.Value Or aff Is Nothing Then
            Return 0
        Else
            Return aff
        End If

    End Function

    Public Shared Function EliminarTodosLosComercialesCliente(CodigoCliente As String, CodigoEmpleado As Integer) As Integer

        Dim Sel As String

        If CodigoCliente <> "" Then
            Sel = "DELETE FROM ClientesComerciales WHERE CodigoCliente = '" & CodigoCliente & "'"
        Else
            Sel = "DELETE FROM ClientesComerciales WHERE CodigoEmpleado = " & CodigoEmpleado
        End If

        Dim bd As New BaseDatos

        Dim aff As Object
        aff = bd.Execute(Sel, False)
        bd.CerrarBD()
        If aff Is DBNull.Value Or aff Is Nothing Then
            Return 0
        Else
            Return aff
        End If

    End Function

    Public Shared Function EliminarComercialDeComercialesCliente(CodigoEmpleado As Integer) As Integer

        Dim Sel As String
        Sel = "DELETE FROM ClientesComerciales WHERE CodigoEmpleado = " & CodigoEmpleado

        Dim bd As New BaseDatos

        Dim aff As Object
        aff = bd.Execute(Sel, False)
        bd.CerrarBD()
        If aff Is DBNull.Value Or aff Is Nothing Then
            Return 0
        Else
            Return aff
        End If

    End Function

    Public Shared Function ObtenerDireccionEnvioPrincipalCliente(CodigoCliente As String) As String

        Dim Sel As String
        Sel = "SELECT Nombre FROM DireccionesEnvio WHERE CodigoCliente = '" & CodigoCliente & "'"

        Dim bd As New BaseDatos

        Dim aff As Object
        aff = bd.Execute(Sel, False)
        bd.CerrarBD()
        If aff Is DBNull.Value Or aff Is Nothing Then
            Return ""
        Else
            Return aff
        End If

    End Function
    'Public Shared Function EliminarAccesoUsuario(CodigoEmpleado As Integer) As Integer

    '    Dim Sel As String
    '    Sel = "UPDATE Usuarios SET Baja = 1 WHERE Codigo  = " & CodigoEmpleado

    '    Dim bd As New BaseDatos(1)

    '    Dim aff As Object
    '    aff = bd.Execute(Sel, False)
    '    bd.CerrarBD()
    '    If aff Is DBNull.Value Or aff Is Nothing Then
    '        Return 0
    '    Else
    '        Return aff
    '    End If

    'End Function

    Public Shared Function InsertarComercialesCliente(CodigoCliente As String, CodigoEmpleado As Integer, Principal As Boolean) As Integer

        Dim Princ As Integer
        Dim Sel As String
        Dim bd As New BaseDatos
        If Principal Then

            Princ = 1
            Sel = "UPDATE ClientesComerciales SET Principal = 0 WHERE CodigoCliente = '" & CodigoCliente & "'"
            bd.Execute(Sel)
        Else
            Princ = 0

        End If


        Sel = "INSERT INTO ClientesComerciales VALUES (" & CodigoEmpleado & ", '" & CodigoCliente & "', " & Princ & ")"



        Dim aff As Object
        aff = bd.Execute(Sel, False)
        bd.CerrarBD()
        If aff Is DBNull.Value Or aff Is Nothing Then
            Return 0
        Else
            Return aff
        End If

    End Function

End Class

Public Class ArticulosCampos
    Public CodigoArticulo As String
    Public Articulo As String
    Public Precio As Double
    Public IVAPor As Double
    Public Familia As String
    Public SubFamilia As String
    Public Marca As String

End Class


