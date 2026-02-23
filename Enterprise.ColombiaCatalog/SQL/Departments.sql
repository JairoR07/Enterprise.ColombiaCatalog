USE [ColombiaCatalogDb]
GO

/****** Object:  Table [dbo].[Departments]    Script Date: 23/02/2026 5:33:48 p. m. ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Departments](
	[Id] [int] NOT NULL,
	[RegionId] [int] NOT NULL,
	[Name] [nvarchar](200) NOT NULL,
	[Description] [nvarchar](max) NULL,
	[Surface] [int] NULL,
	[Population] [int] NULL,
	[PostalCode] [nvarchar](20) NULL,
	[SyncedAtUtc] [datetime2](7) NOT NULL,
	[CityCapitalId] [int] NULL,
	[Municipalities] [int] NULL,
	[PhonePrefix] [nvarchar](10) NULL,
	[CountryId] [int] NULL,
 CONSTRAINT [PK_Departments] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[Departments]  WITH CHECK ADD  CONSTRAINT [FK_Departments_Regions] FOREIGN KEY([RegionId])
REFERENCES [dbo].[Regions] ([Id])
GO

ALTER TABLE [dbo].[Departments] CHECK CONSTRAINT [FK_Departments_Regions]
GO


