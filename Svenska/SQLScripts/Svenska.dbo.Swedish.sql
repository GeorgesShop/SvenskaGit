-- Recreate dbo.Swedish in the existing Svenska database.
-- Column order matches SvenskaDataSet and the upload/download field list.
-- String sizes follow the Svenska typed DataSet. French uses the LesMots
-- dbo.French.French size: nvarchar(80).
-- IDNum is assigned by the application (not an identity).

USE [Svenska];
GO

IF OBJECT_ID(N'dbo.Swedish', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Swedish]
    (
        [IDNum]      int           NOT NULL,
        [Infinitive] nvarchar(50)  NULL,
        [Swedish]    nvarchar(50)  NOT NULL,
        [sLevel]     tinyint       NOT NULL,
        [English]    nvarchar(120) NOT NULL,
        [French]     nvarchar(80)  NULL,
        [IPA]        nvarchar(30)  NULL,
        [Definition] nvarchar(120) NULL,
        [Antonym]    nvarchar(120) NULL,
        [WFunc]      nvarchar(1)   NOT NULL,
        [Tense]      nvarchar(1)   NULL,
        [AuxFunc]    nvarchar(1)   NULL,
        [ExFunc]     nvarchar(1)   NULL,
        [SPhrase]    nvarchar(380) NULL,
        [EPhrase]    nvarchar(380) NULL,
        [User1]      tinyint       NULL,
        [User2]      tinyint       NULL,
        [User3]      tinyint       NULL,
        [User4]      tinyint       NULL,
        [User5]      tinyint       NULL,
        [Memo]       nvarchar(120) NULL,
        [Frequency]  int           NULL,
        CONSTRAINT [PK_Swedish] PRIMARY KEY CLUSTERED ([IDNum])
    );
END
GO
