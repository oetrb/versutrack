USE [Versuchstierhaltung]
GO
/****** Object:  Table [dbo].[Animals]    Script Date: 26.06.2025 13:23:58 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Animals](
	[AnimalID] [int] IDENTITY(1,1) NOT NULL,
	[AnimalNumber] [varchar](50) NULL,
	[Sex] [char](1) NULL,
	[BirthDate] [date] NULL,
	[DeathDate] [date] NULL,
	[Genotype] [varchar](100) NULL,
	[Status] [varchar](100) NULL,
	[Comment] [text] NULL,
	[Origin] [varchar](100) NULL,
	[MotherID] [int] NULL,
	[FatherID] [int] NULL,
	[Generation] [varchar](20) NULL,
	[EntryDate] [date] NULL,
	[ExitDate] [date] NULL,
	[CageID] [int] NULL,
	[SpeciesID] [int] NULL,
	[StrainID] [int] NULL,
	[LineID] [int] NULL,
	[ResearchGroupID] [int] NULL,
	[ApprovalID] [int] NULL,
 CONSTRAINT [PK__Animals__A21A7327889547CB] PRIMARY KEY CLUSTERED 
(
	[AnimalID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Approvals]    Script Date: 26.06.2025 13:23:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Approvals](
	[ApprovalID] [int] IDENTITY(1,1) NOT NULL,
	[ApprovalNumber] [varchar](100) NULL,
	[ProjectLeader] [varchar](100) NULL,
	[ResearchGroup] [varchar](100) NULL,
	[Location] [varchar](100) NULL,
	[ValidFrom] [date] NULL,
	[ValidUntil] [date] NULL,
 CONSTRAINT [PK__Approval__328477D4C64747D1] PRIMARY KEY CLUSTERED 
(
	[ApprovalID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[EarBiopsies]    Script Date: 26.06.2025 13:23:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[EarBiopsies](
	[BiopsyID] [int] NOT NULL,
	[AnimalID] [int] NULL,
	[Date] [date] NULL,
	[Result] [text] NULL,
	[Method] [varchar](100) NULL,
	[Comment] [text] NULL,
PRIMARY KEY CLUSTERED 
(
	[BiopsyID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Euthanasia]    Script Date: 26.06.2025 13:23:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Euthanasia](
	[EuthanasiaID] [int] NOT NULL,
	[AnimalID] [int] NULL,
	[Date] [date] NULL,
	[Method] [varchar](100) NULL,
	[Reason] [text] NULL,
PRIMARY KEY CLUSTERED 
(
	[EuthanasiaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  View [dbo].[AnimalInventoryView]    Script Date: 26.06.2025 13:23:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE VIEW [dbo].[AnimalInventoryView] AS
SELECT
    A.AnimalID,
    A.Sex,
    A.BirthDate,
    A.Generation,
    F.AnimalNumber AS FatherNumber,
    M.AnimalNumber AS MotherNumber,
    A.Origin,
    A.EntryDate,
    A.Genotype,
    E.Date AS BiopsyDate,
    A.Comment AS SpecialRemarks,
    A.ExitDate,
    G.ApprovalNumber AS ApprovalAtExit,
    EU.Reason AS EuthanasiaReason
FROM Animals A
LEFT JOIN Animals F ON A.FatherID = F.AnimalID
LEFT JOIN Animals M ON A.MotherID = M.AnimalID
LEFT JOIN EarBiopsies E ON A.AnimalID = E.AnimalID
LEFT JOIN Euthanasia EU ON A.AnimalID = EU.AnimalID
LEFT JOIN Approvals G ON G.ApprovalID = 1; -- Simplified; may need mapping
GO
/****** Object:  Table [dbo].[AnimalApprovals]    Script Date: 26.06.2025 13:23:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AnimalApprovals](
	[AnimalApprovalID] [int] IDENTITY(1,1) NOT NULL,
	[AnimalID] [int] NOT NULL,
	[ApprovalID] [int] NOT NULL,
	[StartDate] [date] NOT NULL,
	[EndDate] [date] NULL,
PRIMARY KEY CLUSTERED 
(
	[AnimalApprovalID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BreedingGroups]    Script Date: 26.06.2025 13:23:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BreedingGroups](
	[BreedingGroupID] [int] NOT NULL,
	[MaleID] [int] NULL,
	[FemaleID] [int] NULL,
	[StartDate] [date] NULL,
	[EndDate] [date] NULL,
	[Comment] [text] NULL,
PRIMARY KEY CLUSTERED 
(
	[BreedingGroupID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CageAssignments]    Script Date: 26.06.2025 13:23:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CageAssignments](
	[AssignmentID] [int] NOT NULL,
	[CageID] [int] NULL,
	[AnimalID] [int] NULL,
	[FromDate] [date] NULL,
	[ToDate] [date] NULL,
	[Purpose] [varchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[AssignmentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Cages]    Script Date: 26.06.2025 13:23:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Cages](
	[CageID] [int] IDENTITY(1,1) NOT NULL,
	[Location] [varchar](100) NULL,
	[Type] [varchar](100) NULL,
	[Comment] [text] NULL,
	[RoomID] [int] NULL,
 CONSTRAINT [PK__Cages__792D9FBA265AEC97] PRIMARY KEY CLUSTERED 
(
	[CageID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Histology]    Script Date: 26.06.2025 13:23:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Histology](
	[HistologyID] [int] NOT NULL,
	[AnimalID] [int] NULL,
	[FindingDate] [date] NULL,
	[Diagnosis] [text] NULL,
	[Report] [text] NULL,
PRIMARY KEY CLUSTERED 
(
	[HistologyID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Lines]    Script Date: 26.06.2025 13:23:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Lines](
	[LineID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[LineID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Litters]    Script Date: 26.06.2025 13:23:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Litters](
	[LitterID] [int] NOT NULL,
	[LitterDate] [date] NULL,
	[MotherID] [int] NULL,
	[FatherID] [int] NULL,
	[MaleCount] [int] NULL,
	[FemaleCount] [int] NULL,
	[Comment] [text] NULL,
PRIMARY KEY CLUSTERED 
(
	[LitterID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Locations]    Script Date: 26.06.2025 13:23:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Locations](
	[LocationID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
	[Country] [nvarchar](100) NULL,
	[City] [nvarchar](100) NULL,
	[PostalCode] [nvarchar](20) NULL,
	[Street] [nvarchar](100) NULL,
	[HouseNumber] [nvarchar](20) NULL,
	[Description] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[LocationID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ResearchGroups]    Script Date: 26.06.2025 13:23:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ResearchGroups](
	[ResearchGroupID] [int] IDENTITY(1,1) NOT NULL,
	[GroupName] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ResearchGroupID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Rooms]    Script Date: 26.06.2025 13:23:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Rooms](
	[RoomID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
	[LocationID] [int] NOT NULL,
	[Description] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[RoomID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SampleStorage]    Script Date: 26.06.2025 13:23:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SampleStorage](
	[SampleID] [int] NOT NULL,
	[AnimalID] [int] NULL,
	[CollectionDate] [date] NULL,
	[Type] [varchar](100) NULL,
	[StorageLocation] [varchar](100) NULL,
	[Comment] [text] NULL,
PRIMARY KEY CLUSTERED 
(
	[SampleID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Species]    Script Date: 26.06.2025 13:23:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Species](
	[SpeciesID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[SpeciesID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Strains]    Script Date: 26.06.2025 13:23:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Strains](
	[StrainID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[StrainID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Treatments]    Script Date: 26.06.2025 13:23:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Treatments](
	[TreatmentID] [int] NOT NULL,
	[AnimalID] [int] NULL,
	[Date] [date] NULL,
	[Description] [text] NULL,
	[Medication] [varchar](100) NULL,
	[Dosage] [varchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[TreatmentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Weighings]    Script Date: 26.06.2025 13:23:59 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Weighings](
	[WeighingID] [int] NOT NULL,
	[AnimalID] [int] NULL,
	[Date] [date] NULL,
	[WeightGrams] [decimal](5, 2) NULL,
PRIMARY KEY CLUSTERED 
(
	[WeighingID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[AnimalApprovals] ON 
GO
INSERT [dbo].[AnimalApprovals] ([AnimalApprovalID], [AnimalID], [ApprovalID], [StartDate], [EndDate]) VALUES (1, 5, 1, CAST(N'2024-02-01' AS Date), CAST(N'2024-02-28' AS Date))
GO
INSERT [dbo].[AnimalApprovals] ([AnimalApprovalID], [AnimalID], [ApprovalID], [StartDate], [EndDate]) VALUES (2, 6, 1, CAST(N'2024-02-01' AS Date), CAST(N'2024-02-28' AS Date))
GO
INSERT [dbo].[AnimalApprovals] ([AnimalApprovalID], [AnimalID], [ApprovalID], [StartDate], [EndDate]) VALUES (3, 9, 2, CAST(N'2024-03-01' AS Date), NULL)
GO
SET IDENTITY_INSERT [dbo].[AnimalApprovals] OFF
GO
SET IDENTITY_INSERT [dbo].[Animals] ON 
GO
INSERT [dbo].[Animals] ([AnimalID], [AnimalNumber], [Sex], [BirthDate], [DeathDate], [Genotype], [Status], [Comment], [Origin], [MotherID], [FatherID], [Generation], [EntryDate], [ExitDate], [CageID], [SpeciesID], [StrainID], [LineID], [ResearchGroupID], [ApprovalID]) VALUES (1, N'A001', N'F', CAST(N'2023-01-10' AS Date), NULL, N'WT/WT', N'alive', N'Founding female', N'In-house', NULL, NULL, N'0', NULL, NULL, 1, 1, 1, 1, 1, 1)
GO
INSERT [dbo].[Animals] ([AnimalID], [AnimalNumber], [Sex], [BirthDate], [DeathDate], [Genotype], [Status], [Comment], [Origin], [MotherID], [FatherID], [Generation], [EntryDate], [ExitDate], [CageID], [SpeciesID], [StrainID], [LineID], [ResearchGroupID], [ApprovalID]) VALUES (2, N'A002', N'M', CAST(N'2023-01-12' AS Date), NULL, N'WT/WT', N'alive', N'Founding male', N'In-house', NULL, NULL, N'0', NULL, NULL, 2, 1, 1, 1, 1, 1)
GO
INSERT [dbo].[Animals] ([AnimalID], [AnimalNumber], [Sex], [BirthDate], [DeathDate], [Genotype], [Status], [Comment], [Origin], [MotherID], [FatherID], [Generation], [EntryDate], [ExitDate], [CageID], [SpeciesID], [StrainID], [LineID], [ResearchGroupID], [ApprovalID]) VALUES (3, N'A003', N'F', CAST(N'2024-03-15' AS Date), NULL, N'WT/KO', N'alive', N'', N'In-house', 1, 2, N'1', NULL, NULL, 2, 1, 1, 1, 1, 1)
GO
INSERT [dbo].[Animals] ([AnimalID], [AnimalNumber], [Sex], [BirthDate], [DeathDate], [Genotype], [Status], [Comment], [Origin], [MotherID], [FatherID], [Generation], [EntryDate], [ExitDate], [CageID], [SpeciesID], [StrainID], [LineID], [ResearchGroupID], [ApprovalID]) VALUES (4, N'A004', N'M', CAST(N'2024-03-15' AS Date), NULL, N'WT/KO', N'alive', N'', N'In-house', 1, 2, N'1', NULL, NULL, 3, 1, 1, 1, 1, 1)
GO
INSERT [dbo].[Animals] ([AnimalID], [AnimalNumber], [Sex], [BirthDate], [DeathDate], [Genotype], [Status], [Comment], [Origin], [MotherID], [FatherID], [Generation], [EntryDate], [ExitDate], [CageID], [SpeciesID], [StrainID], [LineID], [ResearchGroupID], [ApprovalID]) VALUES (5, N'T001', N'F', CAST(N'2024-01-10' AS Date), NULL, N'WT/KO', N'alive', N'Testmaus in Käfig 3', N'Zuchtlinie A', NULL, NULL, NULL, CAST(N'2024-01-15' AS Date), NULL, 3, 1, 1, 1, 1, 1)
GO
INSERT [dbo].[Animals] ([AnimalID], [AnimalNumber], [Sex], [BirthDate], [DeathDate], [Genotype], [Status], [Comment], [Origin], [MotherID], [FatherID], [Generation], [EntryDate], [ExitDate], [CageID], [SpeciesID], [StrainID], [LineID], [ResearchGroupID], [ApprovalID]) VALUES (6, N'T002', N'M', CAST(N'2024-01-12' AS Date), NULL, N'KO/KO', N'alive', N'Testmaus in Käfig 3', N'Zuchtlinie A', NULL, NULL, NULL, CAST(N'2024-01-15' AS Date), NULL, 3, 1, 1, 1, 1, 1)
GO
INSERT [dbo].[Animals] ([AnimalID], [AnimalNumber], [Sex], [BirthDate], [DeathDate], [Genotype], [Status], [Comment], [Origin], [MotherID], [FatherID], [Generation], [EntryDate], [ExitDate], [CageID], [SpeciesID], [StrainID], [LineID], [ResearchGroupID], [ApprovalID]) VALUES (7, N'T003', N'F', CAST(N'2024-02-01' AS Date), NULL, N'WT/WT', N'alive', N'Testmaus in Käfig 4', N'Zuchtlinie B', NULL, NULL, NULL, CAST(N'2024-02-05' AS Date), NULL, 4, 1, 2, 2, 2, 2)
GO
INSERT [dbo].[Animals] ([AnimalID], [AnimalNumber], [Sex], [BirthDate], [DeathDate], [Genotype], [Status], [Comment], [Origin], [MotherID], [FatherID], [Generation], [EntryDate], [ExitDate], [CageID], [SpeciesID], [StrainID], [LineID], [ResearchGroupID], [ApprovalID]) VALUES (8, N'T004', N'M', CAST(N'2024-02-02' AS Date), NULL, N'WT/KO', N'alive', N'Testmaus in Käfig 4', N'Zuchtlinie B', NULL, NULL, NULL, CAST(N'2024-02-05' AS Date), NULL, 4, 1, 2, 2, 2, 2)
GO
INSERT [dbo].[Animals] ([AnimalID], [AnimalNumber], [Sex], [BirthDate], [DeathDate], [Genotype], [Status], [Comment], [Origin], [MotherID], [FatherID], [Generation], [EntryDate], [ExitDate], [CageID], [SpeciesID], [StrainID], [LineID], [ResearchGroupID], [ApprovalID]) VALUES (9, N'T005', N'F', CAST(N'2024-03-01' AS Date), NULL, N'KO/KO', N'alive', N'Tier für klinische Studie', N'Zuchtlinie C', NULL, NULL, NULL, CAST(N'2024-03-03' AS Date), NULL, 5, 1, 3, 3, 3, 2)
GO
SET IDENTITY_INSERT [dbo].[Animals] OFF
GO
SET IDENTITY_INSERT [dbo].[Approvals] ON 
GO
INSERT [dbo].[Approvals] ([ApprovalID], [ApprovalNumber], [ProjectLeader], [ResearchGroup], [Location], [ValidFrom], [ValidUntil]) VALUES (1, N'G123/45', N'Dr. Smith', N'Immunology', N'Facility 1', CAST(N'2023-01-01' AS Date), CAST(N'2026-01-01' AS Date))
GO
INSERT [dbo].[Approvals] ([ApprovalID], [ApprovalNumber], [ProjectLeader], [ResearchGroup], [Location], [ValidFrom], [ValidUntil]) VALUES (2, N'G123/22', N'Dr. Meier', N'AG Meier', N'Berlin', CAST(N'2022-01-01' AS Date), CAST(N'2025-12-31' AS Date))
GO
INSERT [dbo].[Approvals] ([ApprovalID], [ApprovalNumber], [ProjectLeader], [ResearchGroup], [Location], [ValidFrom], [ValidUntil]) VALUES (3, N'G456/23', N'Dr. Schulz', N'AG Schulz', N'Berlin', CAST(N'2023-01-01' AS Date), CAST(N'2026-12-31' AS Date))
GO
SET IDENTITY_INSERT [dbo].[Approvals] OFF
GO
INSERT [dbo].[BreedingGroups] ([BreedingGroupID], [MaleID], [FemaleID], [StartDate], [EndDate], [Comment]) VALUES (1, 2, 1, CAST(N'2023-12-01' AS Date), CAST(N'2024-03-01' AS Date), N'Successful mating')
GO
INSERT [dbo].[CageAssignments] ([AssignmentID], [CageID], [AnimalID], [FromDate], [ToDate], [Purpose]) VALUES (1, 1, 1, CAST(N'2023-01-10' AS Date), NULL, N'Breeding')
GO
INSERT [dbo].[CageAssignments] ([AssignmentID], [CageID], [AnimalID], [FromDate], [ToDate], [Purpose]) VALUES (2, 1, 2, CAST(N'2023-01-12' AS Date), NULL, N'Breeding')
GO
INSERT [dbo].[CageAssignments] ([AssignmentID], [CageID], [AnimalID], [FromDate], [ToDate], [Purpose]) VALUES (3, 2, 3, CAST(N'2024-03-20' AS Date), NULL, N'Weaning')
GO
INSERT [dbo].[CageAssignments] ([AssignmentID], [CageID], [AnimalID], [FromDate], [ToDate], [Purpose]) VALUES (4, 2, 4, CAST(N'2024-03-20' AS Date), NULL, N'Weaning')
GO
SET IDENTITY_INSERT [dbo].[Cages] ON 
GO
INSERT [dbo].[Cages] ([CageID], [Location], [Type], [Comment], [RoomID]) VALUES (1, N'Room A1', N'Type II', N'Breeding cage', 1)
GO
INSERT [dbo].[Cages] ([CageID], [Location], [Type], [Comment], [RoomID]) VALUES (2, N'Room A1', N'Type II', N'Holding cage', 2)
GO
INSERT [dbo].[Cages] ([CageID], [Location], [Type], [Comment], [RoomID]) VALUES (3, N'Raum A101', N'Typ II', N'Testkäfig 1', 1)
GO
INSERT [dbo].[Cages] ([CageID], [Location], [Type], [Comment], [RoomID]) VALUES (4, N'Raum A102', N'Typ II', N'Testkäfig 2', 2)
GO
INSERT [dbo].[Cages] ([CageID], [Location], [Type], [Comment], [RoomID]) VALUES (5, N'Raum B201', N'Typ III', N'Klinischer Käfig', 3)
GO
INSERT [dbo].[Cages] ([CageID], [Location], [Type], [Comment], [RoomID]) VALUES (6, NULL, N'Typ II', N'Konditionierung', 4)
GO
INSERT [dbo].[Cages] ([CageID], [Location], [Type], [Comment], [RoomID]) VALUES (7, NULL, N'Typ I', N'Reserve', 4)
GO
INSERT [dbo].[Cages] ([CageID], [Location], [Type], [Comment], [RoomID]) VALUES (8, NULL, N'Typ II', N'Leer', 5)
GO
SET IDENTITY_INSERT [dbo].[Cages] OFF
GO
INSERT [dbo].[EarBiopsies] ([BiopsyID], [AnimalID], [Date], [Result], [Method], [Comment]) VALUES (1, 3, CAST(N'2024-04-01' AS Date), N'WT/KO', N'PCR', N'Confirmed genotype')
GO
INSERT [dbo].[EarBiopsies] ([BiopsyID], [AnimalID], [Date], [Result], [Method], [Comment]) VALUES (2, 4, CAST(N'2024-04-01' AS Date), N'WT/KO', N'PCR', N'Confirmed genotype')
GO
INSERT [dbo].[Euthanasia] ([EuthanasiaID], [AnimalID], [Date], [Method], [Reason]) VALUES (1, 3, CAST(N'2025-01-01' AS Date), N'CO2', N'End of study')
GO
INSERT [dbo].[Histology] ([HistologyID], [AnimalID], [FindingDate], [Diagnosis], [Report]) VALUES (1, 3, CAST(N'2025-01-10' AS Date), N'Normal morphology', N'No pathological findings')
GO
SET IDENTITY_INSERT [dbo].[Lines] ON 
GO
INSERT [dbo].[Lines] ([LineID], [Name]) VALUES (1, N'Zuchtlinie A')
GO
INSERT [dbo].[Lines] ([LineID], [Name]) VALUES (2, N'Zuchtlinie B')
GO
INSERT [dbo].[Lines] ([LineID], [Name]) VALUES (3, N'Zuchtlinie C')
GO
SET IDENTITY_INSERT [dbo].[Lines] OFF
GO
INSERT [dbo].[Litters] ([LitterID], [LitterDate], [MotherID], [FatherID], [MaleCount], [FemaleCount], [Comment]) VALUES (1, CAST(N'2024-03-15' AS Date), 1, 2, 1, 1, N'First litter')
GO
SET IDENTITY_INSERT [dbo].[Locations] ON 
GO
INSERT [dbo].[Locations] ([LocationID], [Name], [Country], [City], [PostalCode], [Street], [HouseNumber], [Description]) VALUES (1, N'Zentrum für Versuchstierkunde', N'Germany', N'Berlin', N'14195', N'Fabeckstraße', N'34-36', N'Hauptstandort')
GO
INSERT [dbo].[Locations] ([LocationID], [Name], [Country], [City], [PostalCode], [Street], [HouseNumber], [Description]) VALUES (2, N'Tierforschung Nord', N'Germany', N'Hamburg', N'22527', N'Martinistraße', N'52', N'Zweigstelle Hamburg')
GO
SET IDENTITY_INSERT [dbo].[Locations] OFF
GO
SET IDENTITY_INSERT [dbo].[ResearchGroups] ON 
GO
INSERT [dbo].[ResearchGroups] ([ResearchGroupID], [GroupName]) VALUES (1, N'AG Meier')
GO
INSERT [dbo].[ResearchGroups] ([ResearchGroupID], [GroupName]) VALUES (2, N'AG Schulz')
GO
INSERT [dbo].[ResearchGroups] ([ResearchGroupID], [GroupName]) VALUES (3, N'AG Hoffmann')
GO
SET IDENTITY_INSERT [dbo].[ResearchGroups] OFF
GO
SET IDENTITY_INSERT [dbo].[Rooms] ON 
GO
INSERT [dbo].[Rooms] ([RoomID], [Name], [LocationID], [Description]) VALUES (1, N'Raum A101', 1, NULL)
GO
INSERT [dbo].[Rooms] ([RoomID], [Name], [LocationID], [Description]) VALUES (2, N'Raum A102', 1, NULL)
GO
INSERT [dbo].[Rooms] ([RoomID], [Name], [LocationID], [Description]) VALUES (3, N'Raum B201', 2, NULL)
GO
INSERT [dbo].[Rooms] ([RoomID], [Name], [LocationID], [Description]) VALUES (4, N'Raum 202', 2, NULL)
GO
INSERT [dbo].[Rooms] ([RoomID], [Name], [LocationID], [Description]) VALUES (5, N'Raum 203', 2, NULL)
GO
SET IDENTITY_INSERT [dbo].[Rooms] OFF
GO
INSERT [dbo].[SampleStorage] ([SampleID], [AnimalID], [CollectionDate], [Type], [StorageLocation], [Comment]) VALUES (1, 3, CAST(N'2025-01-01' AS Date), N'Ear tissue', N'Freezer A', N'Post-mortem')
GO
SET IDENTITY_INSERT [dbo].[Species] ON 
GO
INSERT [dbo].[Species] ([SpeciesID], [Name]) VALUES (1, N'Mus musculus')
GO
SET IDENTITY_INSERT [dbo].[Species] OFF
GO
SET IDENTITY_INSERT [dbo].[Strains] ON 
GO
INSERT [dbo].[Strains] ([StrainID], [Name]) VALUES (1, N'C57BL/6')
GO
INSERT [dbo].[Strains] ([StrainID], [Name]) VALUES (2, N'BALB/c')
GO
INSERT [dbo].[Strains] ([StrainID], [Name]) VALUES (3, N'129Sv')
GO
SET IDENTITY_INSERT [dbo].[Strains] OFF
GO
INSERT [dbo].[Treatments] ([TreatmentID], [AnimalID], [Date], [Description], [Medication], [Dosage]) VALUES (1, 3, CAST(N'2024-06-01' AS Date), N'Pain relief post biopsy', N'Carprofen', N'5 mg/kg')
GO
INSERT [dbo].[Weighings] ([WeighingID], [AnimalID], [Date], [WeightGrams]) VALUES (1, 3, CAST(N'2024-04-01' AS Date), CAST(20.50 AS Decimal(5, 2)))
GO
INSERT [dbo].[Weighings] ([WeighingID], [AnimalID], [Date], [WeightGrams]) VALUES (2, 4, CAST(N'2024-04-01' AS Date), CAST(21.30 AS Decimal(5, 2)))
GO
ALTER TABLE [dbo].[AnimalApprovals]  WITH CHECK ADD  CONSTRAINT [FK_AnimalApprovals_Animal] FOREIGN KEY([AnimalID])
REFERENCES [dbo].[Animals] ([AnimalID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AnimalApprovals] CHECK CONSTRAINT [FK_AnimalApprovals_Animal]
GO
ALTER TABLE [dbo].[AnimalApprovals]  WITH CHECK ADD  CONSTRAINT [FK_AnimalApprovals_Approval] FOREIGN KEY([ApprovalID])
REFERENCES [dbo].[Approvals] ([ApprovalID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AnimalApprovals] CHECK CONSTRAINT [FK_AnimalApprovals_Approval]
GO
ALTER TABLE [dbo].[Animals]  WITH CHECK ADD  CONSTRAINT [FK__Animals__FatherI__5EBF139D] FOREIGN KEY([FatherID])
REFERENCES [dbo].[Animals] ([AnimalID])
GO
ALTER TABLE [dbo].[Animals] CHECK CONSTRAINT [FK__Animals__FatherI__5EBF139D]
GO
ALTER TABLE [dbo].[Animals]  WITH CHECK ADD  CONSTRAINT [FK__Animals__MotherI__5DCAEF64] FOREIGN KEY([MotherID])
REFERENCES [dbo].[Animals] ([AnimalID])
GO
ALTER TABLE [dbo].[Animals] CHECK CONSTRAINT [FK__Animals__MotherI__5DCAEF64]
GO
ALTER TABLE [dbo].[Animals]  WITH CHECK ADD  CONSTRAINT [FK_Animals_Approvals] FOREIGN KEY([ApprovalID])
REFERENCES [dbo].[Approvals] ([ApprovalID])
GO
ALTER TABLE [dbo].[Animals] CHECK CONSTRAINT [FK_Animals_Approvals]
GO
ALTER TABLE [dbo].[Animals]  WITH CHECK ADD  CONSTRAINT [FK_Animals_Cages] FOREIGN KEY([CageID])
REFERENCES [dbo].[Cages] ([CageID])
GO
ALTER TABLE [dbo].[Animals] CHECK CONSTRAINT [FK_Animals_Cages]
GO
ALTER TABLE [dbo].[Animals]  WITH CHECK ADD  CONSTRAINT [FK_Animals_Lines] FOREIGN KEY([LineID])
REFERENCES [dbo].[Lines] ([LineID])
GO
ALTER TABLE [dbo].[Animals] CHECK CONSTRAINT [FK_Animals_Lines]
GO
ALTER TABLE [dbo].[Animals]  WITH CHECK ADD  CONSTRAINT [FK_Animals_ResearchGroups] FOREIGN KEY([ResearchGroupID])
REFERENCES [dbo].[ResearchGroups] ([ResearchGroupID])
GO
ALTER TABLE [dbo].[Animals] CHECK CONSTRAINT [FK_Animals_ResearchGroups]
GO
ALTER TABLE [dbo].[Animals]  WITH CHECK ADD  CONSTRAINT [FK_Animals_Species] FOREIGN KEY([SpeciesID])
REFERENCES [dbo].[Species] ([SpeciesID])
GO
ALTER TABLE [dbo].[Animals] CHECK CONSTRAINT [FK_Animals_Species]
GO
ALTER TABLE [dbo].[Animals]  WITH CHECK ADD  CONSTRAINT [FK_Animals_Strains] FOREIGN KEY([StrainID])
REFERENCES [dbo].[Strains] ([StrainID])
GO
ALTER TABLE [dbo].[Animals] CHECK CONSTRAINT [FK_Animals_Strains]
GO
ALTER TABLE [dbo].[BreedingGroups]  WITH CHECK ADD  CONSTRAINT [FK__BreedingG__Femal__6EF57B66] FOREIGN KEY([FemaleID])
REFERENCES [dbo].[Animals] ([AnimalID])
GO
ALTER TABLE [dbo].[BreedingGroups] CHECK CONSTRAINT [FK__BreedingG__Femal__6EF57B66]
GO
ALTER TABLE [dbo].[BreedingGroups]  WITH CHECK ADD  CONSTRAINT [FK__BreedingG__MaleI__6E01572D] FOREIGN KEY([MaleID])
REFERENCES [dbo].[Animals] ([AnimalID])
GO
ALTER TABLE [dbo].[BreedingGroups] CHECK CONSTRAINT [FK__BreedingG__MaleI__6E01572D]
GO
ALTER TABLE [dbo].[CageAssignments]  WITH CHECK ADD  CONSTRAINT [FK__CageAssig__Anima__6B24EA82] FOREIGN KEY([AnimalID])
REFERENCES [dbo].[Animals] ([AnimalID])
GO
ALTER TABLE [dbo].[CageAssignments] CHECK CONSTRAINT [FK__CageAssig__Anima__6B24EA82]
GO
ALTER TABLE [dbo].[CageAssignments]  WITH CHECK ADD  CONSTRAINT [FK__CageAssig__CageI__6A30C649] FOREIGN KEY([CageID])
REFERENCES [dbo].[Cages] ([CageID])
GO
ALTER TABLE [dbo].[CageAssignments] CHECK CONSTRAINT [FK__CageAssig__CageI__6A30C649]
GO
ALTER TABLE [dbo].[Cages]  WITH CHECK ADD  CONSTRAINT [FK_Cages_Rooms] FOREIGN KEY([RoomID])
REFERENCES [dbo].[Rooms] ([RoomID])
GO
ALTER TABLE [dbo].[Cages] CHECK CONSTRAINT [FK_Cages_Rooms]
GO
ALTER TABLE [dbo].[EarBiopsies]  WITH CHECK ADD  CONSTRAINT [FK__EarBiopsi__Anima__656C112C] FOREIGN KEY([AnimalID])
REFERENCES [dbo].[Animals] ([AnimalID])
GO
ALTER TABLE [dbo].[EarBiopsies] CHECK CONSTRAINT [FK__EarBiopsi__Anima__656C112C]
GO
ALTER TABLE [dbo].[Euthanasia]  WITH CHECK ADD  CONSTRAINT [FK__Euthanasi__Anima__797309D9] FOREIGN KEY([AnimalID])
REFERENCES [dbo].[Animals] ([AnimalID])
GO
ALTER TABLE [dbo].[Euthanasia] CHECK CONSTRAINT [FK__Euthanasi__Anima__797309D9]
GO
ALTER TABLE [dbo].[Histology]  WITH CHECK ADD  CONSTRAINT [FK__Histology__Anima__7F2BE32F] FOREIGN KEY([AnimalID])
REFERENCES [dbo].[Animals] ([AnimalID])
GO
ALTER TABLE [dbo].[Histology] CHECK CONSTRAINT [FK__Histology__Anima__7F2BE32F]
GO
ALTER TABLE [dbo].[Litters]  WITH CHECK ADD  CONSTRAINT [FK__Litters__FatherI__628FA481] FOREIGN KEY([FatherID])
REFERENCES [dbo].[Animals] ([AnimalID])
GO
ALTER TABLE [dbo].[Litters] CHECK CONSTRAINT [FK__Litters__FatherI__628FA481]
GO
ALTER TABLE [dbo].[Litters]  WITH CHECK ADD  CONSTRAINT [FK__Litters__MotherI__619B8048] FOREIGN KEY([MotherID])
REFERENCES [dbo].[Animals] ([AnimalID])
GO
ALTER TABLE [dbo].[Litters] CHECK CONSTRAINT [FK__Litters__MotherI__619B8048]
GO
ALTER TABLE [dbo].[SampleStorage]  WITH CHECK ADD  CONSTRAINT [FK__SampleSto__Anima__7C4F7684] FOREIGN KEY([AnimalID])
REFERENCES [dbo].[Animals] ([AnimalID])
GO
ALTER TABLE [dbo].[SampleStorage] CHECK CONSTRAINT [FK__SampleSto__Anima__7C4F7684]
GO
ALTER TABLE [dbo].[Treatments]  WITH CHECK ADD  CONSTRAINT [FK__Treatment__Anima__73BA3083] FOREIGN KEY([AnimalID])
REFERENCES [dbo].[Animals] ([AnimalID])
GO
ALTER TABLE [dbo].[Treatments] CHECK CONSTRAINT [FK__Treatment__Anima__73BA3083]
GO
ALTER TABLE [dbo].[Weighings]  WITH CHECK ADD  CONSTRAINT [FK__Weighings__Anima__76969D2E] FOREIGN KEY([AnimalID])
REFERENCES [dbo].[Animals] ([AnimalID])
GO
ALTER TABLE [dbo].[Weighings] CHECK CONSTRAINT [FK__Weighings__Anima__76969D2E]
GO
