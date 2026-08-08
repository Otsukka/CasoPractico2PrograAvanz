IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'CASO_PRACTICO_RESERVACIONES')
BEGIN
    CREATE DATABASE CASO_PRACTICO_RESERVACIONES;
END
GO

USE CASO_PRACTICO_RESERVACIONES
GO

IF OBJECT_ID(N'dbo.HABITACIONES', N'U') IS NULL
BEGIN
    CREATE TABLE HABITACIONES (
        Id int identity (1,1) not null,
        CodigoDeHabitacion varchar(7) not null,
        NombreDeHabitacion varchar(30) not null,
        CantidadDeHuespedesPermitidos int not null,
        CantidadDeCamas int not null,
        CantidadDeBanos int not null,
        Ubicacion varchar(10) not null,
        EncargadoDeLimpieza varchar(100) not null,
        TipoDeHabitacion int not null,
        CostoDeLimpieza decimal(18,2) not null,
        CostoDeReserva decimal(18,2) not null,
        FechaDeRegistro datetime not null,
        FechaDeModificacion datetime,
        Estado bit
    );
END
GO

IF OBJECT_ID(N'dbo.RESERVACIONES', N'U') IS NULL
BEGIN
    CREATE TABLE RESERVACIONES (
        Id int identity (1,1) not null,
        NombreDeLaPersona varchar(150) not null,
        Identificacion varchar(30) not null,
        Telefono varchar(10) not null,
        Correo varchar(50) not null,
        FechaNacimiento datetime not null,
        Direccion varchar(200) not null,
        MontoTotal decimal(18,2) not null,
        FechaInicioReserva datetime not null,
        FechaFinReserva datetime not null,
        FechaDeRegistro datetime not null,
        IdHabitacion int not null
    );
END
GO

IF OBJECT_ID(N'dbo.AspNetRoles', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetRoles](
        [Id] [nvarchar](128) NOT NULL,
        [Name] [nvarchar](256) NOT NULL,
        CONSTRAINT [PK_dbo.AspNetRoles] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

IF OBJECT_ID(N'dbo.AspNetUsers', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetUsers](
        [Id] [nvarchar](128) NOT NULL,
        [Email] [nvarchar](256) NULL,
        [EmailConfirmed] [bit] NOT NULL,
        [PasswordHash] [nvarchar](max) NULL,
        [SecurityStamp] [nvarchar](max) NULL,
        [PhoneNumber] [nvarchar](max) NULL,
        [PhoneNumberConfirmed] [bit] NOT NULL,
        [TwoFactorEnabled] [bit] NOT NULL,
        [LockoutEndDateUtc] [datetime] NULL,
        [LockoutEnabled] [bit] NOT NULL,
        [AccessFailedCount] [int] NOT NULL,
        [UserName] [nvarchar](256) NOT NULL,
        CONSTRAINT [PK_dbo.AspNetUsers] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

IF OBJECT_ID(N'dbo.AspNetUserClaims', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetUserClaims](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [UserId] [nvarchar](128) NOT NULL,
        [ClaimType] [nvarchar](max) NULL,
        [ClaimValue] [nvarchar](max) NULL,
        CONSTRAINT [PK_dbo.AspNetUserClaims] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

IF OBJECT_ID(N'dbo.AspNetUserLogins', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetUserLogins](
        [LoginProvider] [nvarchar](128) NOT NULL,
        [ProviderKey] [nvarchar](128) NOT NULL,
        [UserId] [nvarchar](128) NOT NULL,
        CONSTRAINT [PK_dbo.AspNetUserLogins] PRIMARY KEY CLUSTERED ([LoginProvider] ASC, [ProviderKey] ASC, [UserId] ASC)
    );
END
GO

IF OBJECT_ID(N'dbo.AspNetUserRoles', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AspNetUserRoles](
        [UserId] [nvarchar](128) NOT NULL,
        [RoleId] [nvarchar](128) NOT NULL,
        CONSTRAINT [PK_dbo.AspNetUserRoles] PRIMARY KEY CLUSTERED ([UserId] ASC, [RoleId] ASC)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_dbo.AspNetUserClaims_dbo.AspNetUsers_UserId')
BEGIN
    ALTER TABLE [dbo].[AspNetUserClaims] WITH CHECK ADD CONSTRAINT [FK_dbo.AspNetUserClaims_dbo.AspNetUsers_UserId] FOREIGN KEY([UserId])
    REFERENCES [dbo].[AspNetUsers] ([Id])
    ON DELETE CASCADE;
    ALTER TABLE [dbo].[AspNetUserClaims] CHECK CONSTRAINT [FK_dbo.AspNetUserClaims_dbo.AspNetUsers_UserId];
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_dbo.AspNetUserLogins_dbo.AspNetUsers_UserId')
BEGIN
    ALTER TABLE [dbo].[AspNetUserLogins] WITH CHECK ADD CONSTRAINT [FK_dbo.AspNetUserLogins_dbo.AspNetUsers_UserId] FOREIGN KEY([UserId])
    REFERENCES [dbo].[AspNetUsers] ([Id])
    ON DELETE CASCADE;
    ALTER TABLE [dbo].[AspNetUserLogins] CHECK CONSTRAINT [FK_dbo.AspNetUserLogins_dbo.AspNetUsers_UserId];
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_dbo.AspNetUserRoles_dbo.AspNetRoles_RoleId')
BEGIN
    ALTER TABLE [dbo].[AspNetUserRoles] WITH CHECK ADD CONSTRAINT [FK_dbo.AspNetUserRoles_dbo.AspNetRoles_RoleId] FOREIGN KEY([RoleId])
    REFERENCES [dbo].[AspNetRoles] ([Id])
    ON DELETE CASCADE;
    ALTER TABLE [dbo].[AspNetUserRoles] CHECK CONSTRAINT [FK_dbo.AspNetUserRoles_dbo.AspNetRoles_RoleId];
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_dbo.AspNetUserRoles_dbo.AspNetUsers_UserId')
BEGIN
    ALTER TABLE [dbo].[AspNetUserRoles] WITH CHECK ADD CONSTRAINT [FK_dbo.AspNetUserRoles_dbo.AspNetUsers_UserId] FOREIGN KEY([UserId])
    REFERENCES [dbo].[AspNetUsers] ([Id])
    ON DELETE CASCADE;
    ALTER TABLE [dbo].[AspNetUserRoles] CHECK CONSTRAINT [FK_dbo.AspNetUserRoles_dbo.AspNetUsers_UserId];
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE Name = N'Administrador')
BEGIN
    INSERT INTO dbo.AspNetRoles (Id, Name) VALUES (NEWID(), N'Administrador');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE Name = N'Cliente')
BEGIN
    INSERT INTO dbo.AspNetRoles (Id, Name) VALUES (NEWID(), N'Cliente');
END
GO
