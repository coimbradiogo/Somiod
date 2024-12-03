CREATE TABLE [dbo].[Application] (
    [Id]                INT           IDENTITY (1, 1) NOT NULL,
    [Name]              NVARCHAR (50) NOT NULL,
    [Creation_datetime] DATETIME      NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

CREATE TABLE [dbo].[Container] (
    [Id]                INT          IDENTITY (1, 1) NOT NULL,
    [Name]              VARCHAR (50) NOT NULL,
    [Creation_datetime] DATETIME     NOT NULL,
    [Parent]            INT          NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    FOREIGN KEY ([Parent]) REFERENCES [dbo].[Application] ([Id])
);

CREATE TABLE [dbo].[Notification] (
    [Id]                INT          IDENTITY (1, 1) NOT NULL,
    [Name]              VARCHAR (50) NOT NULL,
    [Creation_datetime] DATETIME     NOT NULL,
    [Parent]            INT          NOT NULL,
    [Event]             INT          NOT NULL,
    [Endpoint]          VARCHAR (50) NOT NULL,
    [Enabled]           BIT          NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    FOREIGN KEY ([Parent]) REFERENCES [dbo].[Container] ([Id])
);

CREATE TABLE [dbo].[Record] (
    [Id]                INT           IDENTITY (1, 1) NOT NULL,
    [Name]              VARCHAR (50)  NOT NULL,
    [Content]           VARCHAR (150) NOT NULL,
    [Creation_datetime] DATETIME      NOT NULL,
    [Parent]            INT           NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    FOREIGN KEY ([Parent]) REFERENCES [dbo].[Container] ([Id])
);