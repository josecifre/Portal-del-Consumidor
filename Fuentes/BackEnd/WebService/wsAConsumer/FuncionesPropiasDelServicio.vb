Imports System.Data
Imports System.Diagnostics
Imports System.Diagnostics.EventLogEntryType




Module FuncionesPropiasDelServicio
    'Public Sub EscribeLog(ByVal Mensaje As String, Optional ByVal Tipo As System.Diagnostics.EventLogEntryType = Information, Optional ByVal EventID As Integer = 0)

    '    Try
    '        If Not EventLog.SourceExists("WebServiceEstudios") Then
    '            EventLog.CreateEventSource("WebServiceEstudios", "WebServiceEstudiosLog")
    '        End If
    '        Dim myLog As New EventLog
    '        myLog.Source = "WSconsumolabEstudios"
    '        myLog.WriteEntry(Mensaje, Tipo, EventID)
    '    Catch ex As Exception

    '    End Try
    'End Sub
    'Public Sub EscribeLog(ByVal Mensaje As String, Optional ByVal Tipo As System.Diagnostics.EventLogEntryType = Information, Optional ByVal EventID As Integer = 0)

    '    'Try
    '    '    If Not EventLog.SourceExists("WebServicePreventa") Then
    '    '        EventLog.CreateEventSource("WebServicePreventa", "WebServicePreventa")
    '    '    End If
    '    '    Dim myLog As New EventLog
    '    '    myLog.Source = "WebServicePreventa"
    '    '    myLog.WriteEntry(Mensaje, Tipo, EventID)
    '    'Catch ex As Exception

    '    'End Try

    '    Try
    '        EnviarCorreoConCuentaConfigurada("", "josecifre@tresbits.es", "", "Error en WebServiceController", Mensaje, "Controller")

    '    Catch ex As Exception

    '    End Try
    ' End Sub


    Public Function pf_ReplaceTrueFalse(ByVal cadena As Boolean) As Byte
        If cadena Then
            Return 1
        Else
            Return 0
        End If
    End Function
End Module
