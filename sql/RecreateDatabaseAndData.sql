USE [master]
GO
/****** Object:  Database [mvc2025TermProject]    Script Date: 11/28/2025 4:45:02 AM ******/
CREATE DATABASE [mvc2025TermProject]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'mvc2025TermProject', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\DATA\mvc2025TermProject.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'mvc2025TermProject_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\DATA\mvc2025TermProject_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF
GO
ALTER DATABASE [mvc2025TermProject] SET COMPATIBILITY_LEVEL = 160
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [mvc2025TermProject].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [mvc2025TermProject] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [mvc2025TermProject] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [mvc2025TermProject] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [mvc2025TermProject] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [mvc2025TermProject] SET ARITHABORT OFF 
GO
ALTER DATABASE [mvc2025TermProject] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [mvc2025TermProject] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [mvc2025TermProject] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [mvc2025TermProject] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [mvc2025TermProject] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [mvc2025TermProject] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [mvc2025TermProject] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [mvc2025TermProject] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [mvc2025TermProject] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [mvc2025TermProject] SET  ENABLE_BROKER 
GO
ALTER DATABASE [mvc2025TermProject] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [mvc2025TermProject] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [mvc2025TermProject] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [mvc2025TermProject] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [mvc2025TermProject] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [mvc2025TermProject] SET READ_COMMITTED_SNAPSHOT ON 
GO
ALTER DATABASE [mvc2025TermProject] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [mvc2025TermProject] SET RECOVERY FULL 
GO
ALTER DATABASE [mvc2025TermProject] SET  MULTI_USER 
GO
ALTER DATABASE [mvc2025TermProject] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [mvc2025TermProject] SET DB_CHAINING OFF 
GO
ALTER DATABASE [mvc2025TermProject] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [mvc2025TermProject] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [mvc2025TermProject] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [mvc2025TermProject] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
EXEC sys.sp_db_vardecimal_storage_format N'mvc2025TermProject', N'ON'
GO
ALTER DATABASE [mvc2025TermProject] SET QUERY_STORE = ON
GO
ALTER DATABASE [mvc2025TermProject] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [mvc2025TermProject]
GO
/****** Object:  Table [dbo].[__EFMigrationsHistory]    Script Date: 11/28/2025 4:45:03 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[__EFMigrationsHistory](
	[MigrationId] [nvarchar](150) NOT NULL,
	[ProductVersion] [nvarchar](32) NOT NULL,
 CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY CLUSTERED 
(
	[MigrationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetRoleClaims]    Script Date: 11/28/2025 4:45:03 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetRoleClaims](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RoleId] [nvarchar](450) NOT NULL,
	[ClaimType] [nvarchar](max) NULL,
	[ClaimValue] [nvarchar](max) NULL,
 CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetRoles]    Script Date: 11/28/2025 4:45:03 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetRoles](
	[Id] [nvarchar](450) NOT NULL,
	[Name] [nvarchar](256) NULL,
	[NormalizedName] [nvarchar](256) NULL,
	[ConcurrencyStamp] [nvarchar](max) NULL,
 CONSTRAINT [PK_AspNetRoles] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetUserClaims]    Script Date: 11/28/2025 4:45:03 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUserClaims](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [nvarchar](450) NOT NULL,
	[ClaimType] [nvarchar](max) NULL,
	[ClaimValue] [nvarchar](max) NULL,
 CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetUserLogins]    Script Date: 11/28/2025 4:45:03 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUserLogins](
	[LoginProvider] [nvarchar](128) NOT NULL,
	[ProviderKey] [nvarchar](128) NOT NULL,
	[ProviderDisplayName] [nvarchar](max) NULL,
	[UserId] [nvarchar](450) NOT NULL,
 CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY CLUSTERED 
(
	[LoginProvider] ASC,
	[ProviderKey] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetUserRoles]    Script Date: 11/28/2025 4:45:03 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUserRoles](
	[UserId] [nvarchar](450) NOT NULL,
	[RoleId] [nvarchar](450) NOT NULL,
 CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC,
	[RoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetUsers]    Script Date: 11/28/2025 4:45:03 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUsers](
	[Id] [nvarchar](450) NOT NULL,
	[UserName] [nvarchar](256) NULL,
	[NormalizedUserName] [nvarchar](256) NULL,
	[Email] [nvarchar](256) NULL,
	[NormalizedEmail] [nvarchar](256) NULL,
	[EmailConfirmed] [bit] NOT NULL,
	[PasswordHash] [nvarchar](max) NULL,
	[SecurityStamp] [nvarchar](max) NULL,
	[ConcurrencyStamp] [nvarchar](max) NULL,
	[PhoneNumber] [nvarchar](max) NULL,
	[PhoneNumberConfirmed] [bit] NOT NULL,
	[TwoFactorEnabled] [bit] NOT NULL,
	[LockoutEnd] [datetimeoffset](7) NULL,
	[LockoutEnabled] [bit] NOT NULL,
	[AccessFailedCount] [int] NOT NULL,
	[DateOfBirth] [datetime2](7) NOT NULL,
	[FirstName] [nvarchar](50) NOT NULL,
	[LastName] [nvarchar](50) NOT NULL,
	[MiddleName] [nvarchar](50) NULL,
	[Municipality] [nvarchar](100) NOT NULL,
	[StreetAddress] [nvarchar](100) NOT NULL,
 CONSTRAINT [PK_AspNetUsers] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetUserTokens]    Script Date: 11/28/2025 4:45:03 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUserTokens](
	[UserId] [nvarchar](450) NOT NULL,
	[LoginProvider] [nvarchar](128) NOT NULL,
	[Name] [nvarchar](128) NOT NULL,
	[Value] [nvarchar](max) NULL,
 CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC,
	[LoginProvider] ASC,
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[CategoryList]    Script Date: 11/28/2025 4:45:03 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CategoryList](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[PendingDescription] [nvarchar](max) NULL,
	[ApprovedCategoryName] [nvarchar](max) NULL,
	[ApprovedDescription] [nvarchar](max) NULL,
	[PendingCategoryName] [nvarchar](max) NULL,
	[OwnerId] [nvarchar](450) NULL,
 CONSTRAINT [PK_CategoryList] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ImagesList]    Script Date: 11/28/2025 4:45:03 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ImagesList](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[FileName] [nvarchar](max) NOT NULL,
	[FilePath] [nvarchar](max) NOT NULL,
	[FileType] [nvarchar](max) NOT NULL,
	[FileSize] [int] NOT NULL,
	[Description] [nvarchar](max) NULL,
	[AltText] [nvarchar](max) NULL,
	[UploadDateTime] [datetime2](7) NULL,
	[ImageStatus] [int] NOT NULL,
	[RecipeID] [int] NULL,
	[OwnerEmail] [nvarchar](max) NULL,
	[IsMainImage] [bit] NULL,
 CONSTRAINT [PK_ImagesList] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[IngredientList]    Script Date: 11/28/2025 4:45:03 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[IngredientList](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[ApprovedIngredientName] [nvarchar](max) NULL,
	[ApprovedIngredientType] [nvarchar](max) NULL,
	[PendingIngredientName] [nvarchar](max) NULL,
	[PendingIngredientType] [nvarchar](max) NULL,
	[OwnerId] [nvarchar](450) NULL,
	[ApprovedDescription] [nvarchar](max) NULL,
	[PendingDescription] [nvarchar](max) NULL,
 CONSTRAINT [PK_IngredientList] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[RecipeIngredient]    Script Date: 11/28/2025 4:45:03 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RecipeIngredient](
	[RecipeID] [int] NOT NULL,
	[IngredientID] [int] NOT NULL,
	[Amount] [decimal](5, 2) NULL,
	[Unit] [nvarchar](max) NULL,
 CONSTRAINT [PK_RecipeIngredient] PRIMARY KEY CLUSTERED 
(
	[RecipeID] ASC,
	[IngredientID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[RecipeList]    Script Date: 11/28/2025 4:45:03 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RecipeList](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[RecipeName] [nvarchar](max) NOT NULL,
	[Instructions] [nvarchar](max) NOT NULL,
	[Tips] [nvarchar](max) NULL,
	[Serving] [int] NULL,
	[PreparationTime] [int] NULL,
	[CookingTime] [int] NULL,
	[Temperature] [float] NULL,
	[CreationDate] [datetime2](7) NULL,
	[Status] [int] NULL,
	[OwnerId] [nvarchar](450) NULL,
	[CategoryID] [int] NULL,
	[Equipment] [nvarchar](max) NULL,
	[Links] [nvarchar](max) NULL,
	[NutritionInformation] [nvarchar](max) NULL,
 CONSTRAINT [PK_RecipeList] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'00000000000000_CreateIdentitySchema', N'8.0.20')
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20251101001031_addedRecipeCategoryIngredientModel', N'8.0.20')
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20251101001515_addedRelationShipBetweenUserRecipeModel', N'8.0.20')
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20251101003514_addedRelationShipBetweenRecipeCategoryModel', N'8.0.20')
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20251101005402_addedRecipeIngredientModel', N'8.0.20')
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20251111174301_updatedCategoryModel', N'8.0.20')
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20251113033256_updatedIngredientModel', N'8.0.20')
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20251113235749_addedOwnderToCategoryAndIngredient', N'8.0.20')
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20251114213651_addedDescriptionFieldInIngredientModel', N'8.0.20')
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20251114213849_untrackedStatusFieldInCategoryIngredientModel', N'8.0.20')
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20251121040509_changedRecipeIngredientAmountToDecimal', N'8.0.20')
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20251121151437_addedImageModel', N'8.0.20')
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20251121152549_updatedRecipeModel', N'8.0.20')
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20251121155529_addedRelationshipBetweenImageRecipeModel', N'8.0.20')
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20251124172554_addedApplicationUserModel', N'8.0.20')
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20251128000956_addedOwnerEmailToRecipeImageModel', N'8.0.20')
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20251128041725_addedValueToRecipeImageModelToTrackMainImage', N'8.0.20')
GO
INSERT [dbo].[AspNetUsers] ([Id], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed], [PasswordHash], [SecurityStamp], [ConcurrencyStamp], [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount], [DateOfBirth], [FirstName], [LastName], [MiddleName], [Municipality], [StreetAddress]) VALUES (N'18e27bb3-e5d1-4843-a391-598f363a4fc7', N'bruno@bruno.com', N'BRUNO@BRUNO.COM', N'bruno@bruno.com', N'BRUNO@BRUNO.COM', 1, N'AQAAAAIAAYagAAAAEAojfdw1e3RowYnwBJU0seSrwlS3e1Ih1NuUX+QVcGOd5fJg1BiHcvESbYrmuCkjwA==', N'CR52MQ4OWMLTJTIMM3DRSDLFUW24PD6Z', N'd1d42012-7dc4-474a-aaff-4531565e6d37', NULL, 0, 0, NULL, 1, 0, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), N'', N'', NULL, N'', N'')
GO
INSERT [dbo].[AspNetUsers] ([Id], [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed], [PasswordHash], [SecurityStamp], [ConcurrencyStamp], [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount], [DateOfBirth], [FirstName], [LastName], [MiddleName], [Municipality], [StreetAddress]) VALUES (N'22e1fd3e-844c-4d9b-a93b-0802f1c06984', N'admin@admin.com', N'ADMIN@ADMIN.COM', N'admin@admin.com', N'ADMIN@ADMIN.COM', 1, N'AQAAAAIAAYagAAAAENNL8hSpZmxtf/vpg8DXK5dDb+hFYEsA3G3/zvRQNggfFs/+k0jFEFYM+VOZirEF3A==', N'OFDNZRMZTSWXS6RY3Q6QTOBGR463WZMJ', N'69f02c00-5c96-4dee-8ea0-76c6fb75d7bf', NULL, 0, 0, NULL, 1, 0, CAST(N'0001-01-01T00:00:00.0000000' AS DateTime2), N'', N'', NULL, N'', N'')
GO
SET IDENTITY_INSERT [dbo].[CategoryList] ON 
GO
INSERT [dbo].[CategoryList] ([ID], [PendingDescription], [ApprovedCategoryName], [ApprovedDescription], [PendingCategoryName], [OwnerId]) VALUES (1, N'Good food, but more', N'Americano', N'Everything and the kitchen sink.', N'Americano', N'18e27bb3-e5d1-4843-a391-598f363a4fc7')
GO
INSERT [dbo].[CategoryList] ([ID], [PendingDescription], [ApprovedCategoryName], [ApprovedDescription], [PendingCategoryName], [OwnerId]) VALUES (2, NULL, N'Breakfast', N'It’s brunch every day.', NULL, N'18e27bb3-e5d1-4843-a391-598f363a4fc7')
GO
INSERT [dbo].[CategoryList] ([ID], [PendingDescription], [ApprovedCategoryName], [ApprovedDescription], [PendingCategoryName], [OwnerId]) VALUES (3, NULL, N'Chinese', N'Think burgers and fries but more.', NULL, N'22e1fd3e-844c-4d9b-a93b-0802f1c06984')
GO
INSERT [dbo].[CategoryList] ([ID], [PendingDescription], [ApprovedCategoryName], [ApprovedDescription], [PendingCategoryName], [OwnerId]) VALUES (4, N'Your favorite dishes Grandma never made you.', NULL, NULL, N'Diner', N'18e27bb3-e5d1-4843-a391-598f363a4fc7')
GO
INSERT [dbo].[CategoryList] ([ID], [PendingDescription], [ApprovedCategoryName], [ApprovedDescription], [PendingCategoryName], [OwnerId]) VALUES (5, N'Delicious', N'Italian', N'Your favorite dishes Grandma never made you.', N'Italiano', N'22e1fd3e-844c-4d9b-a93b-0802f1c06984')
GO
INSERT [dbo].[CategoryList] ([ID], [PendingDescription], [ApprovedCategoryName], [ApprovedDescription], [PendingCategoryName], [OwnerId]) VALUES (6, NULL, N'Lounge', N'Hold the veggies.', NULL, N'18e27bb3-e5d1-4843-a391-598f363a4fc7')
GO
INSERT [dbo].[CategoryList] ([ID], [PendingDescription], [ApprovedCategoryName], [ApprovedDescription], [PendingCategoryName], [OwnerId]) VALUES (7, NULL, N'Meat Lovers', N'Hold the veggies.', NULL, N'22e1fd3e-844c-4d9b-a93b-0802f1c06984')
GO
INSERT [dbo].[CategoryList] ([ID], [PendingDescription], [ApprovedCategoryName], [ApprovedDescription], [PendingCategoryName], [OwnerId]) VALUES (8, NULL, N'Mexican', N'How about a siesta.', NULL, N'22e1fd3e-844c-4d9b-a93b-0802f1c06984')
GO
INSERT [dbo].[CategoryList] ([ID], [PendingDescription], [ApprovedCategoryName], [ApprovedDescription], [PendingCategoryName], [OwnerId]) VALUES (9, NULL, N'Dessert', N'Yummy yum yum', NULL, N'18e27bb3-e5d1-4843-a391-598f363a4fc7')
GO
INSERT [dbo].[CategoryList] ([ID], [PendingDescription], [ApprovedCategoryName], [ApprovedDescription], [PendingCategoryName], [OwnerId]) VALUES (10, NULL, NULL, NULL, N'Mongolian', N'22e1fd3e-844c-4d9b-a93b-0802f1c06984')
GO
SET IDENTITY_INSERT [dbo].[CategoryList] OFF
GO
SET IDENTITY_INSERT [dbo].[ImagesList] ON 
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (1, N'chickenparm1.jpg', N'/Uploads/TempFiles/chickenparm1.jpg', N'image/jpeg', 150000, N'A jpg file, 150000 KB, uploaded on 11/28/2025 1:52:41 AM by user bruno@bruno.com associated with Recipe ID 1.', N'Golden crispy chicken parmesan topped with melted cheese and marinara sauce', CAST(N'2025-11-28T01:52:41.0977373' AS DateTime2), 0, 1, N'bruno@bruno.com', 1)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (2, N'chickenparm2.jpg', N'/Uploads/TempFiles/chickenparm2.jpg', N'image/jpeg', 120000, N'A jpg file, 120000 KB, uploaded on 11/28/2025 1:53:41 AM by user bruno@bruno.com associated with Recipe ID 1.', N'Side angle showing layers of breaded chicken, sauce, and cheese', CAST(N'2025-11-28T01:53:41.0977373' AS DateTime2), 0, 1, N'bruno@bruno.com', 0)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (3, N'chickenparm3.jpg', N'/Uploads/TempFiles/chickenparm3.jpg', N'image/jpeg', 180000, N'A jpg file, 180000 KB, uploaded on 11/28/2025 1:54:41 AM by user bruno@bruno.com associated with Recipe ID 2.', N'Fresh green salad topped with medium-rare sliced steak', CAST(N'2025-11-28T01:54:41.0977373' AS DateTime2), 1, 1, N'bruno@bruno.com', 0)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (4, N'chickenparm4.jpg', N'/Uploads/TempFiles/chickenparm4.jpg', N'image/jpeg', 95000, N'A jpg file, 95000 KB, uploaded on 11/28/2025 1:54:41 AM by user bruno@bruno.com associated with Recipe ID 2.', N'Close-up of perfectly seared steak slices with pink center', CAST(N'2025-11-28T01:55:41.0977373' AS DateTime2), 1, 1, N'bruno@bruno.com', 0)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (5, N'stickytoffee.jpg', N'/Uploads/TempFiles/stickytoffee.jpg', N'image/jpeg', 58715, N'A jpg file, 58715 KB, uploaded on 11/28/2025 3:16:50 AM by user bruno@bruno.com associated with Recipe ID 8.', N'sticky toffee pudding on a plate', CAST(N'2025-11-28T03:16:50.9441168' AS DateTime2), 0, 8, N'bruno@bruno.com', 1)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (6, N'stickytoffee2.jpg', N'/Uploads/TempFiles/stickytoffee2.jpg', N'image/jpeg', 8530, N'A jpg file, 8530 KB, uploaded on 11/28/2025 3:18:24 AM by user bruno@bruno.com associated with Recipe ID 8.', N'oozing with goodness', CAST(N'2025-11-28T03:18:24.9961345' AS DateTime2), 0, 8, N'bruno@bruno.com', 0)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (7, N'stickytoffee3.jpg', N'/Uploads/TempFiles/stickytoffee3.jpg', N'image/jpeg', 7050, N'A jpg file, 7050 KB, uploaded on 11/28/2025 3:19:07 AM by user bruno@bruno.com associated with Recipe ID 8.', N'delicious toffee', CAST(N'2025-11-28T03:19:07.0678066' AS DateTime2), 0, 8, N'bruno@bruno.com', 0)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (8, N'stickytoffee4.jpg', N'/Uploads/TempFiles/stickytoffee4.jpg', N'image/jpeg', 5115, N'A jpg file, 5115 KB, uploaded on 11/28/2025 3:19:58 AM by user bruno@bruno.com associated with Recipe ID 8.', N'more syrup than toffee', CAST(N'2025-11-28T03:19:58.0954397' AS DateTime2), 0, 8, N'bruno@bruno.com', 0)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (9, N'stickytoffee5.jpg', N'/Uploads/TempFiles/stickytoffee5.jpg', N'image/jpeg', 5956, N'A jpg file, 5956 KB, uploaded on 11/28/2025 3:20:40 AM by user bruno@bruno.com associated with Recipe ID 8.', N'looks like it''s about to be eaten', CAST(N'2025-11-28T03:20:40.0914729' AS DateTime2), 0, 8, N'bruno@bruno.com', 0)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (10, N'stickytoffee6.jpg', N'/Uploads/TempFiles/stickytoffee6.jpg', N'image/jpeg', 4240, N'A jpg file, 4240 KB, uploaded on 11/28/2025 3:21:35 AM by user bruno@bruno.com associated with Recipe ID 8.', N'the perfect dessert', CAST(N'2025-11-28T03:21:35.5765210' AS DateTime2), 0, 8, N'bruno@bruno.com', 0)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (11, N'goulash1.jpg', N'/Uploads/TempFiles/goulash1.jpg', N'image/jpeg', 15558, N'A jpg file, 15558 KB, uploaded on 11/28/2025 3:25:41 AM by user bruno@bruno.com associated with Recipe ID 9.', N'delicious meal in a dish', CAST(N'2025-11-28T03:25:41.5339901' AS DateTime2), 0, 9, N'bruno@bruno.com', 1)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (12, N'goulash2.jpg', N'/Uploads/TempFiles/goulash2.jpg', N'image/jpeg', 15558, N'A jpg file, 15558 KB, uploaded on 11/28/2025 3:26:17 AM by user bruno@bruno.com associated with Recipe ID 9.', N'yummy yum', CAST(N'2025-11-28T03:26:17.1395659' AS DateTime2), 0, 9, N'bruno@bruno.com', 0)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (13, N'goulash3.jpg', N'/Uploads/TempFiles/goulash3.jpg', N'image/jpeg', 12320, N'A jpg file, 12320 KB, uploaded on 11/28/2025 3:26:55 AM by user bruno@bruno.com associated with Recipe ID 9.', N'a bowl full of flavor', CAST(N'2025-11-28T03:26:55.4168755' AS DateTime2), 0, 9, N'bruno@bruno.com', 0)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (14, N'bananasplit4.jpg', N'/Uploads/TempFiles/bananasplit4.jpg', N'image/jpeg', 9464, N'A jpg file, 9464 KB, uploaded on 11/28/2025 3:32:10 AM by user bruno@bruno.com associated with Recipe ID 10.', N'banana split on a dish', CAST(N'2025-11-28T03:32:10.0309969' AS DateTime2), 0, 10, N'bruno@bruno.com', 0)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (15, N'bananasplit3.jpg', N'/Uploads/TempFiles/bananasplit3.jpg', N'image/jpeg', 10106, N'A jpg file, 10106 KB, uploaded on 11/28/2025 3:32:22 AM by user bruno@bruno.com associated with Recipe ID 10.', N'best served cold', CAST(N'2025-11-28T03:32:22.0127564' AS DateTime2), 0, 10, N'bruno@bruno.com', 1)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (16, N'bananasplit2.jpg', N'/Uploads/TempFiles/bananasplit2.jpg', N'image/jpeg', 16798, N'A jpg file, 16798 KB, uploaded on 11/28/2025 3:32:34 AM by user bruno@bruno.com associated with Recipe ID 10.', N'banana split cherry on top', CAST(N'2025-11-28T03:32:34.6769614' AS DateTime2), 0, 10, N'bruno@bruno.com', 0)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (17, N'bananasplit1.jpg', N'/Uploads/TempFiles/bananasplit1.jpg', N'image/jpeg', 7332, N'A jpg file, 7332 KB, uploaded on 11/28/2025 3:32:45 AM by user bruno@bruno.com associated with Recipe ID 10.', N'cold dessert', CAST(N'2025-11-28T03:32:45.7575328' AS DateTime2), 0, 10, N'bruno@bruno.com', 0)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (18, N'kabab2.jpg', N'/Uploads/TempFiles/kabab2.jpg', N'image/jpeg', 12712, N'A jpg file, 12712 KB, uploaded on 11/28/2025 3:37:04 AM by user admin@admin.com associated with Recipe ID 11.', N'meat on a stick', CAST(N'2025-11-28T03:37:04.3763269' AS DateTime2), 0, 11, N'admin@admin.com', 1)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (19, N'kabab4.jpg', N'/Uploads/TempFiles/kabab4.jpg', N'image/jpeg', 16981, N'A jpg file, 16981 KB, uploaded on 11/28/2025 3:37:19 AM by user admin@admin.com associated with Recipe ID 11.', N'delicious bbq', CAST(N'2025-11-28T03:37:19.8644408' AS DateTime2), 0, 11, N'admin@admin.com', 0)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (20, N'kabab1.jpg', N'/Uploads/TempFiles/kabab1.jpg', N'image/jpeg', 15237, N'A jpg file, 15237 KB, uploaded on 11/28/2025 3:37:38 AM by user admin@admin.com associated with Recipe ID 11.', N'bbq delight', CAST(N'2025-11-28T03:37:38.6895881' AS DateTime2), 0, 11, N'admin@admin.com', 0)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (21, N'peasoup2.jpg', N'/Uploads/TempFiles/peasoup2.jpg', N'image/jpeg', 9855, N'A jpg file, 9855 KB, uploaded on 11/28/2025 3:41:24 AM by user admin@admin.com associated with Recipe ID 12.', N'warm and delicious pea soup in a bowl', CAST(N'2025-11-28T03:41:24.8289375' AS DateTime2), 0, 12, N'admin@admin.com', 1)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (22, N'peasoup.jpg', N'/Uploads/TempFiles/peasoup.jpg', N'image/jpeg', 8840, N'A jpg file, 8840 KB, uploaded on 11/28/2025 3:42:00 AM by user admin@admin.com associated with Recipe ID 12.', N'grade A pea soup', CAST(N'2025-11-28T03:42:00.0012462' AS DateTime2), 0, 12, N'admin@admin.com', 0)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (23, N'peasoup3.jpg', N'/Uploads/TempFiles/peasoup3.jpg', N'image/jpeg', 9357, N'A jpg file, 9357 KB, uploaded on 11/28/2025 3:42:16 AM by user admin@admin.com associated with Recipe ID 12.', N'warm and delicious', CAST(N'2025-11-28T03:42:16.9210510' AS DateTime2), 0, 12, N'admin@admin.com', 0)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (24, N'chocolatecake.jpg', N'/Uploads/TempFiles/chocolatecake.jpg', N'image/jpeg', 8109, N'A jpg file, 8109 KB, uploaded on 11/28/2025 3:43:11 AM by user admin@admin.com associated with Recipe ID 5.', N'hearty and delicious', CAST(N'2025-11-28T03:43:11.1507476' AS DateTime2), 1, 5, N'admin@admin.com', 1)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (25, N'macandcheese.jpg', N'/Uploads/TempFiles/macandcheese.jpg', N'image/jpeg', 13443, N'A jpg file, 13443 KB, uploaded on 11/28/2025 3:43:59 AM by user admin@admin.com associated with Recipe ID 7.', N'ooey gooey', CAST(N'2025-11-28T03:43:59.6499683' AS DateTime2), 0, 7, N'admin@admin.com', 1)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (26, N'jello.jpg', N'/Uploads/TempFiles/jello.jpg', N'image/jpeg', 6536, N'A jpg file, 6536 KB, uploaded on 11/28/2025 3:44:38 AM by user admin@admin.com associated with Recipe ID 6.', N'frozen treat', CAST(N'2025-11-28T03:44:38.8950563' AS DateTime2), 1, 6, N'admin@admin.com', 1)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (27, N'vanilla.jpg', N'/Uploads/TempFiles/vanilla.jpg', N'image/jpeg', 5755, N'A jpg file, 5755 KB, uploaded on 11/28/2025 3:45:27 AM by user admin@admin.com associated with Recipe ID 4.', N'cold and good', CAST(N'2025-11-28T03:45:27.2884239' AS DateTime2), 0, 4, N'admin@admin.com', 1)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (28, N'ceasarsalad.jpg', N'/Uploads/TempFiles/ceasarsalad.jpg', N'image/jpeg', 15101, N'A jpg file, 15101 KB, uploaded on 11/28/2025 3:46:28 AM by user bruno@bruno.com associated with Recipe ID 3.', N'mixed and delicious', CAST(N'2025-11-28T03:46:28.6213861' AS DateTime2), 1, 3, N'bruno@bruno.com', 1)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (29, N'steaksalad.jpg', N'/Uploads/TempFiles/steaksalad.jpg', N'image/jpeg', 14809, N'A jpg file, 14809 KB, uploaded on 11/28/2025 3:48:32 AM by user bruno@bruno.com associated with Recipe ID 2.', N'more meat on a plate, less greens', CAST(N'2025-11-28T03:48:32.1176680' AS DateTime2), 1, 2, N'bruno@bruno.com', 1)
GO
SET IDENTITY_INSERT [dbo].[ImagesList] OFF
GO
SET IDENTITY_INSERT [dbo].[IngredientList] ON 
GO
INSERT [dbo].[IngredientList] ([ID], [ApprovedIngredientName], [ApprovedIngredientType], [PendingIngredientName], [PendingIngredientType], [OwnerId], [ApprovedDescription], [PendingDescription]) VALUES (1, N'Celery', N'Vegetable', NULL, NULL, N'18e27bb3-e5d1-4843-a391-598f363a4fc7', N'All Vegetables', NULL)
GO
INSERT [dbo].[IngredientList] ([ID], [ApprovedIngredientName], [ApprovedIngredientType], [PendingIngredientName], [PendingIngredientType], [OwnerId], [ApprovedDescription], [PendingDescription]) VALUES (2, N'Carrot', N'Vegetable', NULL, NULL, N'18e27bb3-e5d1-4843-a391-598f363a4fc7', N'All Vegetables', NULL)
GO
INSERT [dbo].[IngredientList] ([ID], [ApprovedIngredientName], [ApprovedIngredientType], [PendingIngredientName], [PendingIngredientType], [OwnerId], [ApprovedDescription], [PendingDescription]) VALUES (3, N'Onion', N'Vegetable', NULL, NULL, N'22e1fd3e-844c-4d9b-a93b-0802f1c06984', N'All Vegetables', NULL)
GO
INSERT [dbo].[IngredientList] ([ID], [ApprovedIngredientName], [ApprovedIngredientType], [PendingIngredientName], [PendingIngredientType], [OwnerId], [ApprovedDescription], [PendingDescription]) VALUES (4, NULL, NULL, N'Potatoe', N'Vegetable', N'22e1fd3e-844c-4d9b-a93b-0802f1c06984', NULL, N'Veggie')
GO
INSERT [dbo].[IngredientList] ([ID], [ApprovedIngredientName], [ApprovedIngredientType], [PendingIngredientName], [PendingIngredientType], [OwnerId], [ApprovedDescription], [PendingDescription]) VALUES (5, N'Cheese', N'Dairy', NULL, NULL, N'18e27bb3-e5d1-4843-a391-598f363a4fc7', N'All Diary', NULL)
GO
INSERT [dbo].[IngredientList] ([ID], [ApprovedIngredientName], [ApprovedIngredientType], [PendingIngredientName], [PendingIngredientType], [OwnerId], [ApprovedDescription], [PendingDescription]) VALUES (6, N'Chicken', N'Poultry', NULL, NULL, N'22e1fd3e-844c-4d9b-a93b-0802f1c06984', N'All Meats', NULL)
GO
INSERT [dbo].[IngredientList] ([ID], [ApprovedIngredientName], [ApprovedIngredientType], [PendingIngredientName], [PendingIngredientType], [OwnerId], [ApprovedDescription], [PendingDescription]) VALUES (7, N'Steak', N'Beef', NULL, NULL, N'22e1fd3e-844c-4d9b-a93b-0802f1c06984', N'All Meats', NULL)
GO
INSERT [dbo].[IngredientList] ([ID], [ApprovedIngredientName], [ApprovedIngredientType], [PendingIngredientName], [PendingIngredientType], [OwnerId], [ApprovedDescription], [PendingDescription]) VALUES (8, N'Hamburger', N'Beef', N'Ground Beef', N'Protein', N'18e27bb3-e5d1-4843-a391-598f363a4fc7', N'All Meats', N'All Protein')
GO
INSERT [dbo].[IngredientList] ([ID], [ApprovedIngredientName], [ApprovedIngredientType], [PendingIngredientName], [PendingIngredientType], [OwnerId], [ApprovedDescription], [PendingDescription]) VALUES (9, N'Eggs', N'Poultry', N'Egg', N'Protein', N'22e1fd3e-844c-4d9b-a93b-0802f1c06984', N'All Poultry', N'All Protein')
GO
INSERT [dbo].[IngredientList] ([ID], [ApprovedIngredientName], [ApprovedIngredientType], [PendingIngredientName], [PendingIngredientType], [OwnerId], [ApprovedDescription], [PendingDescription]) VALUES (10, N'Milk', N'Dairy', NULL, NULL, N'22e1fd3e-844c-4d9b-a93b-0802f1c06984', N'All Diary', NULL)
GO
INSERT [dbo].[IngredientList] ([ID], [ApprovedIngredientName], [ApprovedIngredientType], [PendingIngredientName], [PendingIngredientType], [OwnerId], [ApprovedDescription], [PendingDescription]) VALUES (11, NULL, NULL, N'Macaroni', N'Wheat', N'22e1fd3e-844c-4d9b-a93b-0802f1c06984', NULL, NULL)
GO
INSERT [dbo].[IngredientList] ([ID], [ApprovedIngredientName], [ApprovedIngredientType], [PendingIngredientName], [PendingIngredientType], [OwnerId], [ApprovedDescription], [PendingDescription]) VALUES (12, N'Pepper', N'Spice', NULL, NULL, N'18e27bb3-e5d1-4843-a391-598f363a4fc7', NULL, NULL)
GO
INSERT [dbo].[IngredientList] ([ID], [ApprovedIngredientName], [ApprovedIngredientType], [PendingIngredientName], [PendingIngredientType], [OwnerId], [ApprovedDescription], [PendingDescription]) VALUES (13, N'Salt', N'Spice', NULL, NULL, N'22e1fd3e-844c-4d9b-a93b-0802f1c06984', NULL, NULL)
GO
INSERT [dbo].[IngredientList] ([ID], [ApprovedIngredientName], [ApprovedIngredientType], [PendingIngredientName], [PendingIngredientType], [OwnerId], [ApprovedDescription], [PendingDescription]) VALUES (14, N'Sugar', N'Spice', N'Sugar', N'Sweetener', N'22e1fd3e-844c-4d9b-a93b-0802f1c06984', N'All Spices', N'All Sweets')
GO
INSERT [dbo].[IngredientList] ([ID], [ApprovedIngredientName], [ApprovedIngredientType], [PendingIngredientName], [PendingIngredientType], [OwnerId], [ApprovedDescription], [PendingDescription]) VALUES (15, N'Flour', N'Wheat', NULL, NULL, N'18e27bb3-e5d1-4843-a391-598f363a4fc7', N'All wheat', NULL)
GO
INSERT [dbo].[IngredientList] ([ID], [ApprovedIngredientName], [ApprovedIngredientType], [PendingIngredientName], [PendingIngredientType], [OwnerId], [ApprovedDescription], [PendingDescription]) VALUES (16, NULL, NULL, N'Banana', N'Fruit', N'18e27bb3-e5d1-4843-a391-598f363a4fc7', NULL, N'Don''t cook')
GO
INSERT [dbo].[IngredientList] ([ID], [ApprovedIngredientName], [ApprovedIngredientType], [PendingIngredientName], [PendingIngredientType], [OwnerId], [ApprovedDescription], [PendingDescription]) VALUES (17, NULL, NULL, N'Iced Cream', N'Dessert', N'18e27bb3-e5d1-4843-a391-598f363a4fc7', NULL, N'Cold')
GO
SET IDENTITY_INSERT [dbo].[IngredientList] OFF
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (1, 5, CAST(1.50 AS Decimal(5, 2)), N'cup')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (1, 6, CAST(1.00 AS Decimal(5, 2)), N'breast')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (2, 1, CAST(1.00 AS Decimal(5, 2)), N'stalk')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (2, 7, CAST(1.00 AS Decimal(5, 2)), N'steak')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (3, 5, CAST(0.50 AS Decimal(5, 2)), N'cup')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (3, 9, CAST(1.00 AS Decimal(5, 2)), N'whole')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (3, 12, CAST(0.25 AS Decimal(5, 2)), N'tsp')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (4, 5, CAST(2.00 AS Decimal(5, 2)), N'cup')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (4, 15, CAST(2.50 AS Decimal(5, 2)), N'tbsp')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (8, 9, NULL, NULL)
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (8, 10, NULL, NULL)
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (8, 13, NULL, NULL)
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (8, 14, NULL, NULL)
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (8, 15, NULL, NULL)
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (9, 1, CAST(1.00 AS Decimal(5, 2)), N'whole, diced')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (9, 2, CAST(1.00 AS Decimal(5, 2)), N'whole, diced')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (9, 3, CAST(1.00 AS Decimal(5, 2)), N'whole, diced')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (9, 5, CAST(2.00 AS Decimal(5, 2)), N'cups')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (9, 7, CAST(1.00 AS Decimal(5, 2)), N'cup, diced')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (9, 8, CAST(3.00 AS Decimal(5, 2)), N'lbs')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (9, 11, CAST(3.00 AS Decimal(5, 2)), N'cups')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (9, 12, CAST(3.00 AS Decimal(5, 2)), N'tsp')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (9, 13, CAST(1.00 AS Decimal(5, 2)), N'tsp')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (9, 14, CAST(1.00 AS Decimal(5, 2)), N'pinch')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (10, 10, CAST(2.00 AS Decimal(5, 2)), N'cups')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (10, 16, CAST(2.00 AS Decimal(5, 2)), N'whole')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (10, 17, CAST(3.00 AS Decimal(5, 2)), N'cups')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (11, 1, CAST(2.00 AS Decimal(5, 2)), N'stalks')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (11, 2, CAST(1.00 AS Decimal(5, 2)), N'whole')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (11, 3, CAST(1.00 AS Decimal(5, 2)), N'sliced')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (11, 4, CAST(1.00 AS Decimal(5, 2)), N'sliced')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (11, 7, CAST(1.00 AS Decimal(5, 2)), N'steak, sliced')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (11, 8, CAST(2.00 AS Decimal(5, 2)), N'lbs')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (11, 12, CAST(2.00 AS Decimal(5, 2)), N'tsp')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (11, 13, CAST(1.00 AS Decimal(5, 2)), N'tsp')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (12, 1, CAST(1.00 AS Decimal(5, 2)), N'stalk')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (12, 2, CAST(1.00 AS Decimal(5, 2)), N'diced')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (12, 3, CAST(1.00 AS Decimal(5, 2)), N'diced')
GO
INSERT [dbo].[RecipeIngredient] ([RecipeID], [IngredientID], [Amount], [Unit]) VALUES (12, 10, CAST(1.00 AS Decimal(5, 2)), N'cup')
GO
SET IDENTITY_INSERT [dbo].[RecipeList] ON 
GO
INSERT [dbo].[RecipeList] ([ID], [RecipeName], [Instructions], [Tips], [Serving], [PreparationTime], [CookingTime], [Temperature], [CreationDate], [Status], [OwnerId], [CategoryID], [Equipment], [Links], [NutritionInformation]) VALUES (1, N'Chicken Parm', N'Bread chicken, bake and slather with marinara and cheese.', N'Best served hot with pasta.', 2, 20, 30, 350, CAST(N'2025-11-06T00:00:00.0000000' AS DateTime2), 0, N'18e27bb3-e5d1-4843-a391-598f363a4fc7', 5, NULL, NULL, NULL)
GO
INSERT [dbo].[RecipeList] ([ID], [RecipeName], [Instructions], [Tips], [Serving], [PreparationTime], [CookingTime], [Temperature], [CreationDate], [Status], [OwnerId], [CategoryID], [Equipment], [Links], [NutritionInformation]) VALUES (2, N'Steak Salad', N'Mix steak slices with greens and dressing.', N'Use medium-rare steak for best results.', 5, 25, 9, 500, CAST(N'2025-11-06T00:00:00.0000000' AS DateTime2), 2, N'18e27bb3-e5d1-4843-a391-598f363a4fc7', 7, NULL, NULL, NULL)
GO
INSERT [dbo].[RecipeList] ([ID], [RecipeName], [Instructions], [Tips], [Serving], [PreparationTime], [CookingTime], [Temperature], [CreationDate], [Status], [OwnerId], [CategoryID], [Equipment], [Links], [NutritionInformation]) VALUES (3, N'Ceasar Salad', N'Combine lettuce, croutons, and dressing.', N'Add chicken for extra protein.', 4, 5, NULL, NULL, CAST(N'2025-11-06T00:00:00.0000000' AS DateTime2), 2, N'18e27bb3-e5d1-4843-a391-598f363a4fc7', 5, NULL, NULL, NULL)
GO
INSERT [dbo].[RecipeList] ([ID], [RecipeName], [Instructions], [Tips], [Serving], [PreparationTime], [CookingTime], [Temperature], [CreationDate], [Status], [OwnerId], [CategoryID], [Equipment], [Links], [NutritionInformation]) VALUES (4, N'Vanilla Iced Cream', N'Cottage cheese, honey, vanilla extract', N'Blend chill and serve.', 1, 5, NULL, NULL, CAST(N'2025-11-06T00:00:00.0000000' AS DateTime2), 0, N'22e1fd3e-844c-4d9b-a93b-0802f1c06984', 9, NULL, NULL, NULL)
GO
INSERT [dbo].[RecipeList] ([ID], [RecipeName], [Instructions], [Tips], [Serving], [PreparationTime], [CookingTime], [Temperature], [CreationDate], [Status], [OwnerId], [CategoryID], [Equipment], [Links], [NutritionInformation]) VALUES (5, N'Chocolate Cake', N'Mix everything together and bake.', N'Use toothpick to check doneness.', 8, 25, 45, 350, CAST(N'2025-11-06T00:00:00.0000000' AS DateTime2), 2, N'22e1fd3e-844c-4d9b-a93b-0802f1c06984', 9, NULL, NULL, NULL)
GO
INSERT [dbo].[RecipeList] ([ID], [RecipeName], [Instructions], [Tips], [Serving], [PreparationTime], [CookingTime], [Temperature], [CreationDate], [Status], [OwnerId], [CategoryID], [Equipment], [Links], [NutritionInformation]) VALUES (6, N'Pudding Pops', N'Freeze your pudding.', N'Add chicken for extra protein.', 8, 2, NULL, NULL, CAST(N'2025-11-06T00:00:00.0000000' AS DateTime2), 2, N'22e1fd3e-844c-4d9b-a93b-0802f1c06984', 9, NULL, NULL, NULL)
GO
INSERT [dbo].[RecipeList] ([ID], [RecipeName], [Instructions], [Tips], [Serving], [PreparationTime], [CookingTime], [Temperature], [CreationDate], [Status], [OwnerId], [CategoryID], [Equipment], [Links], [NutritionInformation]) VALUES (7, N'Mac and Cheese', N'Boil pasta, make cheese sauce, combine and bake.', N'Add breadcrumbs on top for crunch.', 8, 15, 30, 350, CAST(N'2025-11-06T00:00:00.0000000' AS DateTime2), 0, N'22e1fd3e-844c-4d9b-a93b-0802f1c06984', 5, NULL, NULL, NULL)
GO
INSERT [dbo].[RecipeList] ([ID], [RecipeName], [Instructions], [Tips], [Serving], [PreparationTime], [CookingTime], [Temperature], [CreationDate], [Status], [OwnerId], [CategoryID], [Equipment], [Links], [NutritionInformation]) VALUES (8, N'Sticky Toffee Pudding', N'Heat your oven, spray your baking dishes with cooking spray, and place on a baking sheet.', N'A delightful dessert that promises to captivate your taste buds', 3, 55, 25, 375, CAST(N'2025-11-28T03:15:00.5807211' AS DateTime2), 0, N'18e27bb3-e5d1-4843-a391-598f363a4fc7', 9, NULL, NULL, NULL)
GO
INSERT [dbo].[RecipeList] ([ID], [RecipeName], [Instructions], [Tips], [Serving], [PreparationTime], [CookingTime], [Temperature], [CreationDate], [Status], [OwnerId], [CategoryID], [Equipment], [Links], [NutritionInformation]) VALUES (9, N'Easy Goulash Recipe', N'Start by browning the ground beef along with the onion and bell pepper. Drain any fat and then toss in garlic until fragrant.
Pour in tomato sauce and diced tomatoes along with beef broth and Worcestershire sauce for some added depth of flavor.
Add in the seasonings as well as dried macaroni noodles and let simmer until the noodles are cooked through.
Finally stir in the cheddar cheese and dig in!
', N'Make sure you use a big pot, as this recipe does make a lot!', 6, 15, 15, 400, CAST(N'2025-11-28T03:24:49.9535349' AS DateTime2), 0, N'18e27bb3-e5d1-4843-a391-598f363a4fc7', 7, NULL, NULL, NULL)
GO
INSERT [dbo].[RecipeList] ([ID], [RecipeName], [Instructions], [Tips], [Serving], [PreparationTime], [CookingTime], [Temperature], [CreationDate], [Status], [OwnerId], [CategoryID], [Equipment], [Links], [NutritionInformation]) VALUES (10, N'Banana Split', N'In the bowl of a stand mixer fitted with the whisk attachment, whisk cream on medium-high speed until stiff peaks form, about 2 minutes. Fit a piping bag with desired piping tip. Using a flexible spatula, gently scrape whipped cream into prepared piping bag. Set aside in refrigerator until ready to use. 
In a banana split dish or large bowl, place halved banana on dish cut side up. Top with 1 scoop vanilla ice cream, 1 scoop chocolate ice cream, and 1 scoop strawberry ice cream. Drizzle ice cream with desired sauces and garnish with toasted walnuts. Pipe whipped cream onto each scoop of ice cream and top each mound of whipped cream with a maraschino cherry. Serve immediately.
', N'The key to the best banana split is knowing which rules to follow and which to break.', 2, 10, NULL, NULL, CAST(N'2025-11-28T03:28:55.8714700' AS DateTime2), 0, N'18e27bb3-e5d1-4843-a391-598f363a4fc7', 9, NULL, NULL, NULL)
GO
INSERT [dbo].[RecipeList] ([ID], [RecipeName], [Instructions], [Tips], [Serving], [PreparationTime], [CookingTime], [Temperature], [CreationDate], [Status], [OwnerId], [CategoryID], [Equipment], [Links], [NutritionInformation]) VALUES (11, N'Mom''s Beef Shish Kabobs', N'Whisk soy sauce, vegetable oil, lemon juice, garlic, mustard, Worcestershire sauce, salt, and black pepper together in a bowl; pour into a resealable plastic bag. Add beef cubes and squeeze out excess air; seal the bag. Marinate in the refrigerator 8 hours or overnight.
Cook the skewers on the preheated grill, turning frequently and brushing generously with the marinade you prepared for basting until nicely browned on all sides and beef is no longer pink in the center, about 15 minutes.', N'Store your leftover shish kabobs in an airtight container in the refrigerator for up to four days', 8, 15, 15, 450, CAST(N'2025-11-28T03:35:52.5448398' AS DateTime2), 0, N'22e1fd3e-844c-4d9b-a93b-0802f1c06984', 10, NULL, NULL, NULL)
GO
INSERT [dbo].[RecipeList] ([ID], [RecipeName], [Instructions], [Tips], [Serving], [PreparationTime], [CookingTime], [Temperature], [CreationDate], [Status], [OwnerId], [CategoryID], [Equipment], [Links], [NutritionInformation]) VALUES (12, N'Canadian Yellow Split Pea Soup with Ham', N'Place ham bone, yellow split peas, celery, carrots, onion, salt, thyme, bay leaf, and pepper into a large pot; pour in water. Bring mixture to a boil and skim off any foam with a spoon.
Remove ham bone from soup; remove meat from ham bone, chop or shred, and return to the pot.

', N'This hearty soup simmers hands-free on the stovetop so you can prepare other dishes — or just relax', 10, 135, 70, 280, CAST(N'2025-11-28T03:40:08.6200675' AS DateTime2), 0, N'22e1fd3e-844c-4d9b-a93b-0802f1c06984', 4, NULL, NULL, NULL)
GO
SET IDENTITY_INSERT [dbo].[RecipeList] OFF
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_AspNetRoleClaims_RoleId]    Script Date: 11/28/2025 4:45:03 AM ******/
CREATE NONCLUSTERED INDEX [IX_AspNetRoleClaims_RoleId] ON [dbo].[AspNetRoleClaims]
(
	[RoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [RoleNameIndex]    Script Date: 11/28/2025 4:45:03 AM ******/
CREATE UNIQUE NONCLUSTERED INDEX [RoleNameIndex] ON [dbo].[AspNetRoles]
(
	[NormalizedName] ASC
)
WHERE ([NormalizedName] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_AspNetUserClaims_UserId]    Script Date: 11/28/2025 4:45:03 AM ******/
CREATE NONCLUSTERED INDEX [IX_AspNetUserClaims_UserId] ON [dbo].[AspNetUserClaims]
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_AspNetUserLogins_UserId]    Script Date: 11/28/2025 4:45:03 AM ******/
CREATE NONCLUSTERED INDEX [IX_AspNetUserLogins_UserId] ON [dbo].[AspNetUserLogins]
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_AspNetUserRoles_RoleId]    Script Date: 11/28/2025 4:45:03 AM ******/
CREATE NONCLUSTERED INDEX [IX_AspNetUserRoles_RoleId] ON [dbo].[AspNetUserRoles]
(
	[RoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [EmailIndex]    Script Date: 11/28/2025 4:45:03 AM ******/
CREATE NONCLUSTERED INDEX [EmailIndex] ON [dbo].[AspNetUsers]
(
	[NormalizedEmail] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [UserNameIndex]    Script Date: 11/28/2025 4:45:03 AM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UserNameIndex] ON [dbo].[AspNetUsers]
(
	[NormalizedUserName] ASC
)
WHERE ([NormalizedUserName] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_CategoryList_OwnerId]    Script Date: 11/28/2025 4:45:03 AM ******/
CREATE NONCLUSTERED INDEX [IX_CategoryList_OwnerId] ON [dbo].[CategoryList]
(
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_ImagesList_RecipeID]    Script Date: 11/28/2025 4:45:03 AM ******/
CREATE NONCLUSTERED INDEX [IX_ImagesList_RecipeID] ON [dbo].[ImagesList]
(
	[RecipeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_IngredientList_OwnerId]    Script Date: 11/28/2025 4:45:03 AM ******/
CREATE NONCLUSTERED INDEX [IX_IngredientList_OwnerId] ON [dbo].[IngredientList]
(
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_RecipeIngredient_IngredientID]    Script Date: 11/28/2025 4:45:03 AM ******/
CREATE NONCLUSTERED INDEX [IX_RecipeIngredient_IngredientID] ON [dbo].[RecipeIngredient]
(
	[IngredientID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_RecipeList_CategoryID]    Script Date: 11/28/2025 4:45:03 AM ******/
CREATE NONCLUSTERED INDEX [IX_RecipeList_CategoryID] ON [dbo].[RecipeList]
(
	[CategoryID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_RecipeList_OwnerId]    Script Date: 11/28/2025 4:45:03 AM ******/
CREATE NONCLUSTERED INDEX [IX_RecipeList_OwnerId] ON [dbo].[RecipeList]
(
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[AspNetUsers] ADD  DEFAULT ('0001-01-01T00:00:00.0000000') FOR [DateOfBirth]
GO
ALTER TABLE [dbo].[AspNetUsers] ADD  DEFAULT (N'') FOR [FirstName]
GO
ALTER TABLE [dbo].[AspNetUsers] ADD  DEFAULT (N'') FOR [LastName]
GO
ALTER TABLE [dbo].[AspNetUsers] ADD  DEFAULT (N'') FOR [Municipality]
GO
ALTER TABLE [dbo].[AspNetUsers] ADD  DEFAULT (N'') FOR [StreetAddress]
GO
ALTER TABLE [dbo].[AspNetRoleClaims]  WITH CHECK ADD  CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY([RoleId])
REFERENCES [dbo].[AspNetRoles] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetRoleClaims] CHECK CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId]
GO
ALTER TABLE [dbo].[AspNetUserClaims]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserClaims] CHECK CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[AspNetUserLogins]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserLogins] CHECK CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[AspNetUserRoles]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY([RoleId])
REFERENCES [dbo].[AspNetRoles] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserRoles] CHECK CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId]
GO
ALTER TABLE [dbo].[AspNetUserRoles]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserRoles] CHECK CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[AspNetUserTokens]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserTokens] CHECK CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[CategoryList]  WITH CHECK ADD  CONSTRAINT [FK_CategoryList_AspNetUsers_OwnerId] FOREIGN KEY([OwnerId])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[CategoryList] CHECK CONSTRAINT [FK_CategoryList_AspNetUsers_OwnerId]
GO
ALTER TABLE [dbo].[ImagesList]  WITH CHECK ADD  CONSTRAINT [FK_RecipeImage_RecipeID] FOREIGN KEY([RecipeID])
REFERENCES [dbo].[RecipeList] ([ID])
GO
ALTER TABLE [dbo].[ImagesList] CHECK CONSTRAINT [FK_RecipeImage_RecipeID]
GO
ALTER TABLE [dbo].[IngredientList]  WITH CHECK ADD  CONSTRAINT [FK_IngredientList_AspNetUsers_OwnerId] FOREIGN KEY([OwnerId])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[IngredientList] CHECK CONSTRAINT [FK_IngredientList_AspNetUsers_OwnerId]
GO
ALTER TABLE [dbo].[RecipeIngredient]  WITH CHECK ADD  CONSTRAINT [FK_RecipeIngredient_IngredientID] FOREIGN KEY([IngredientID])
REFERENCES [dbo].[IngredientList] ([ID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[RecipeIngredient] CHECK CONSTRAINT [FK_RecipeIngredient_IngredientID]
GO
ALTER TABLE [dbo].[RecipeIngredient]  WITH CHECK ADD  CONSTRAINT [FK_RecipeIngredient_RecipeID] FOREIGN KEY([RecipeID])
REFERENCES [dbo].[RecipeList] ([ID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[RecipeIngredient] CHECK CONSTRAINT [FK_RecipeIngredient_RecipeID]
GO
ALTER TABLE [dbo].[RecipeList]  WITH CHECK ADD  CONSTRAINT [FK_Recipe_CategoryID] FOREIGN KEY([CategoryID])
REFERENCES [dbo].[CategoryList] ([ID])
GO
ALTER TABLE [dbo].[RecipeList] CHECK CONSTRAINT [FK_Recipe_CategoryID]
GO
ALTER TABLE [dbo].[RecipeList]  WITH CHECK ADD  CONSTRAINT [FK_RecipeList_AspNetUsers_OwnerId] FOREIGN KEY([OwnerId])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[RecipeList] CHECK CONSTRAINT [FK_RecipeList_AspNetUsers_OwnerId]
GO
USE [master]
GO
ALTER DATABASE [mvc2025TermProject] SET  READ_WRITE 
GO
