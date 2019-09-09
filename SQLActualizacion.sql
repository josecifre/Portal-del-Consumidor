USE [ConsumoData]
GO

/****** Object:  Table [dbo].[ConsumidoresPteRegistro]    Script Date: 18/04/2019 19:32:03 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[ConsumidoresPteRegistro](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Email] [varchar](150) NOT NULL,
	[Pass] [varchar](100) NOT NULL,
	[Fecha] [datetime] NOT NULL,
	[PendienteCompletarRegistro] [bit] NULL,
	[FechaAltaDefinitiva] [datetime] NULL,
	[TokenTemporal] [varchar](150) NULL
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO



/****** Object:  Table [dbo].[ConsumidoresPteRegistroPerdidos]    Script Date: 18/04/2019 19:32:10 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[ConsumidoresPteRegistroPerdidos](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Email] [varchar](150) NOT NULL,
	[Pass] [varchar](100) NOT NULL,
	[Fecha] [datetime] NOT NULL,
	[PendienteCompletarRegistro] [bit] NULL,
	[FechaAltaDefinitiva] [datetime] NULL,
	[TokenTemporal] [varchar](150) NULL
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO



SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[UsuToken](
	[IdUsu] [int] NOT NULL,
	[Token] [varchar](150) NULL,
	[FinToken] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[IdUsu] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO

CREATE TABLE CambiosContrasena (
   ContadorConsumidor INT 
   , ClaveAntes VARCHAR(100)
   , Fecha DATETIME)
GO

 
 CREATE TABLE CambiosContrasenaPte (
   ContadorConsumidor INT 
   , Email VARCHAR(100)
   , Pass VARCHAR(100)
   , Fecha DATETIME
   , TokenTemporal VARCHAR(100)
   , Codigo VARCHAR(10)
   )
go

CREATE TABLE [dbo].[ConsumidoresPendienteRegistroAPP](
	[Contador] [int] NOT NULL,
	[FechaDeInscripcion] [datetime] NULL,
	[Ciudad] [varchar](50) NOT NULL,
	[Nombre] [varchar](150) NOT NULL,
	[NIF] [varchar](50) NOT NULL,
	[Sexo] [varchar](50) NOT NULL,
	[FechaDeNacimiento] [datetime] NULL,
	[Nacionalidad] [varchar](50) NOT NULL,
	[Provincia] [varchar](100) NOT NULL,
	[CodigoPostal] [varchar](20) NOT NULL,
	[TelefonoMovil] [varchar](50) NOT NULL,
	[Email] [varchar](150) NOT NULL,
	[TipoAlta] [varchar](50) NULL,
	[CuentaBancaria] [varchar](50) NOT NULL,
	[ClaveAPP] [varchar](100) NOT NULL,
	AceptaPoliticaPrivacidad datetime,
	AceptaUsuDatosEncuestas datetime,
 CONSTRAINT [PK_ConsumidoresPendienteRegistroAPP] PRIMARY KEY CLUSTERED 
(
	[Contador] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO
ALTER TABLE ConsumidoresPteRegistro
ADD APP_WEB VARCHAR(10)
GO
UPDATE ConsumidoresPteRegistro SET APP_WEB = '' 
GO
ALTER TABLE ConsumidoresPteRegistro
ALTER COLUMN APP_WEB VARCHAR(10) NOT NULL
GO

ALTER TABLE ConsumidoresPteRegistro
ADD Codigo VARCHAR(10)
GO
UPDATE ConsumidoresPteRegistro SET Codigo = '' 
GO
ALTER TABLE ConsumidoresPteRegistro
ALTER COLUMN Codigo VARCHAR(10) NOT NULL
GO

GO
ALTER TABLE ConsumidoresPteRegistroPerdidos
ADD APP_WEB VARCHAR(10)
GO
UPDATE ConsumidoresPteRegistroPerdidos SET APP_WEB = '' 
GO
ALTER TABLE ConsumidoresPteRegistroPerdidos
ALTER COLUMN APP_WEB VARCHAR(10) NOT NULL
GO

ALTER TABLE ConsumidoresPteRegistroPerdidos
ADD Codigo VARCHAR(10)
GO
UPDATE ConsumidoresPteRegistroPerdidos SET Codigo = '' 
GO
ALTER TABLE ConsumidoresPteRegistroPerdidos
ALTER COLUMN Codigo VARCHAR(10) NOT NULL
GO

ALTER TABLE Consumidores 
ADD APPAConsumerActiva bit
GO
UPDATE Consumidores SET APPAConsumerActiva = 0 
GO
ALTER TABLE Consumidores
ALTER COLUMN APPAConsumerActiva BIT NOT NULL
GO
ALTER TABLE Consumidores 
ADD FechaAltaAPPAConsumer datetime
GO

CREATE TABLE [dbo].[DipositivosConAConsumer](
	[Contador] [int] IDENTITY(1,1) NOT NULL,
	[ContadorConsumidor] [int] NOT NULL,
	[RegistrationID] [varchar](500) NOT NULL,
	[FechaAlta] [datetime] NOT NULL,
	[VersionAPP] [varchar](50) NOT NULL,
	PlayerIdOneSignal [varchar](500) NULL,
	VersionSO [varchar](100) NULL,
	Plataforma [varchar](50) NULL,
 CONSTRAINT [PK_DipositivosConAConsumer] PRIMARY KEY CLUSTERED 
(
	[Contador] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[DipositivosConAConsumer] ADD  DEFAULT ('') FOR [VersionAPP]
GO

ALTER TABLE [dbo].[DipositivosConAConsumer]  WITH CHECK ADD  CONSTRAINT [FK_DipositivosConAConsumer_Consumidores] FOREIGN KEY([ContadorConsumidor])
REFERENCES [dbo].[Consumidores] ([Contador])
ON UPDATE CASCADE
ON DELETE CASCADE
GO

ALTER TABLE [dbo].[DipositivosConAConsumer] CHECK CONSTRAINT [FK_DipositivosConAConsumer_Consumidores]
GO



CREATE TABLE [dbo].[DipositivosConAConsumerEliminados](
	[Contador] [int] NOT NULL,
	[ContadorConsumidor] [int] NOT NULL,
	[RegistrationID] [varchar](500) NOT NULL,
	[FechaAlta] [datetime] NOT NULL,
	[VersionAPP] [varchar](50) NOT NULL,
	[PlayerIdOneSignal] [varchar](500) NULL,
	[VersionSO] [varchar](100) NULL,
	[Plataforma] [varchar](50) NULL,
 CONSTRAINT [PK_DipositivosConAConsumerEliminados] PRIMARY KEY CLUSTERED 
(
	[Contador] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[DipositivosConAConsumerEliminados] ADD  DEFAULT ('') FOR [VersionAPP]
GO

ALTER TABLE [dbo].[DipositivosConAConsumerEliminados]  WITH CHECK ADD  CONSTRAINT [FK_DipositivosConAConsumerEliminados_Consumidores] FOREIGN KEY([ContadorConsumidor])
REFERENCES [dbo].[Consumidores] ([Contador])
ON UPDATE CASCADE
ON DELETE CASCADE
GO

ALTER TABLE [dbo].[DipositivosConAConsumerEliminados] CHECK CONSTRAINT [FK_DipositivosConAConsumerEliminados_Consumidores]
GO

CREATE TABLE [dbo].[EncuestasConsumidoresAConsumer](
	[contador] [int] IDENTITY(1,1) NOT NULL,
	[ContadorConsumidor] [int] NOT NULL,
	[IdSurveyMonkey] [varchar](100) NULL,
	[Email] [varchar](100) NULL,
	[Enlace] [varchar](250) NOT NULL,
	[Titulo] [varchar](250) NOT NULL,
	[EAN] [varchar](50) NOT NULL,
	[Descripcion] [varchar](250) NOT NULL,
	[UrlImagen] [varchar](250) NOT NULL,
	[Escanear] BIT NOT NULL,
	[EscaneoObligatorio] BIT NOT NULL,
 
PRIMARY KEY CLUSTERED 
(
	[contador] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO

