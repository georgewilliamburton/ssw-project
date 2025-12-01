USE [mvc2025TermProject]
GO
INSERT [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp]) VALUES (N'17e1d09f-108d-4a74-a854-bf2237a90cef', N'Administrator', N'ADMINISTRATOR', NULL)
GO
INSERT [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp]) VALUES (N'667ec18e-114d-470d-9bbd-dd3971c77b96', N'NormalUser', N'NORMALUSER', NULL)
GO
INSERT [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp]) VALUES (N'833ab646-7eb0-493e-bc52-2d7a62c2f34a', N'Guest', N'GUEST', NULL)
GO
INSERT [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp]) VALUES (N'8aa8d6e2-b96a-4f6f-b942-61c0f5f56a47', N'RecipeOwner', N'RECIPEOWNER', NULL)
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
SET IDENTITY_INSERT [dbo].[RecipeList] ON 
GO
INSERT [dbo].[RecipeList] ([ID], [RecipeName], [Instructions], [Tips], [Serving], [PreparationTime], [CookingTime], [Temperature], [CreationDate], [Status], [OwnerId], [CategoryID], [Equipment], [Links], [NutritionInformation]) VALUES (1, N'Chicken Parm', N'Bread chicken, bake and slather with marinara and cheese.', N'Best served hot with pasta.', 2, 20, 30, 350, CAST(N'2025-11-06T00:00:00.0000000' AS DateTime2), 2, N'18e27bb3-e5d1-4843-a391-598f363a4fc7', 5, NULL, NULL, NULL)
GO
INSERT [dbo].[RecipeList] ([ID], [RecipeName], [Instructions], [Tips], [Serving], [PreparationTime], [CookingTime], [Temperature], [CreationDate], [Status], [OwnerId], [CategoryID], [Equipment], [Links], [NutritionInformation]) VALUES (2, N'Steak Salad', N'Mix steak slices with greens and dressing.', N'Use medium-rare steak for best results.', 5, 25, 9, 500, CAST(N'2025-11-06T00:00:00.0000000' AS DateTime2), 2, N'18e27bb3-e5d1-4843-a391-598f363a4fc7', 7, NULL, NULL, NULL)
GO
INSERT [dbo].[RecipeList] ([ID], [RecipeName], [Instructions], [Tips], [Serving], [PreparationTime], [CookingTime], [Temperature], [CreationDate], [Status], [OwnerId], [CategoryID], [Equipment], [Links], [NutritionInformation]) VALUES (3, N'Ceasar Salad', N'Combine lettuce, croutons, and dressing.', N'Add chicken for extra protein.', 4, 5, NULL, NULL, CAST(N'2025-11-06T00:00:00.0000000' AS DateTime2), 2, N'18e27bb3-e5d1-4843-a391-598f363a4fc7', 5, NULL, NULL, NULL)
GO
INSERT [dbo].[RecipeList] ([ID], [RecipeName], [Instructions], [Tips], [Serving], [PreparationTime], [CookingTime], [Temperature], [CreationDate], [Status], [OwnerId], [CategoryID], [Equipment], [Links], [NutritionInformation]) VALUES (4, N'Vanilla Iced Cream', N'Cottage cheese, honey, vanilla extract', N'Blend chill and serve.', 1, 5, NULL, NULL, CAST(N'2025-11-06T00:00:00.0000000' AS DateTime2), 0, N'22e1fd3e-844c-4d9b-a93b-0802f1c06984', 9, NULL, NULL, NULL)
GO
INSERT [dbo].[RecipeList] ([ID], [RecipeName], [Instructions], [Tips], [Serving], [PreparationTime], [CookingTime], [Temperature], [CreationDate], [Status], [OwnerId], [CategoryID], [Equipment], [Links], [NutritionInformation]) VALUES (5, N'Chocolate Cake', N'Mix everything together and bake.', N'Use toothpick to check doneness.', 8, 25, 45, 350, CAST(N'2025-11-06T00:00:00.0000000' AS DateTime2), 2, N'22e1fd3e-844c-4d9b-a93b-0802f1c06984', 9, NULL, NULL, NULL)
GO
INSERT [dbo].[RecipeList] ([ID], [RecipeName], [Instructions], [Tips], [Serving], [PreparationTime], [CookingTime], [Temperature], [CreationDate], [Status], [OwnerId], [CategoryID], [Equipment], [Links], [NutritionInformation]) VALUES (6, N'Pudding Pops', N'Freeze your pudding.', N'Add chicken for extra protein.', 8, 2, NULL, NULL, CAST(N'2025-11-06T00:00:00.0000000' AS DateTime2), 0, N'22e1fd3e-844c-4d9b-a93b-0802f1c06984', 9, NULL, NULL, NULL)
GO
INSERT [dbo].[RecipeList] ([ID], [RecipeName], [Instructions], [Tips], [Serving], [PreparationTime], [CookingTime], [Temperature], [CreationDate], [Status], [OwnerId], [CategoryID], [Equipment], [Links], [NutritionInformation]) VALUES (7, N'Mac and Cheese', N'Boil pasta, make cheese sauce, combine and bake.', N'Add breadcrumbs on top for crunch.', 8, 15, 30, 350, CAST(N'2025-11-06T00:00:00.0000000' AS DateTime2), 2, N'22e1fd3e-844c-4d9b-a93b-0802f1c06984', 5, NULL, NULL, NULL)
GO
SET IDENTITY_INSERT [dbo].[RecipeList] OFF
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
SET IDENTITY_INSERT [dbo].[ImagesList] ON 
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (1, N'chocolatecake.jpg', N'/Uploads/ApprovedFiles/chocolatecake.jpg', N'image/jpeg', 8109, N'A jpg file, 8109 KB, uploaded on 11/30/2025 7:59:52 PM by user admin@admin.com associated with Recipe ID 5.', N'delicious chocolate cake', CAST(N'2025-11-30T19:59:52.1551431' AS DateTime2), 1, 5, N'admin@admin.com', 1)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (2, N'macandcheese.jpg', N'/Uploads/ApprovedFiles/macandcheese.jpg', N'image/jpeg', 13443, N'A jpg file, 13443 KB, uploaded on 11/30/2025 8:01:12 PM by user admin@admin.com associated with Recipe ID 7.', N'Ooey Gooey Mac And Cheese', CAST(N'2025-11-30T20:01:12.8757682' AS DateTime2), 1, 7, N'admin@admin.com', 1)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (3, N'jello.jpg', N'/Uploads/Tempfiles/jello.jpg', N'image/jpeg', 6536, N'A jpg file, 6536 KB, uploaded on 11/30/2025 8:01:52 PM by user admin@admin.com associated with Recipe ID 6.', N'Frozen and Delicious', CAST(N'2025-11-30T20:01:52.7195233' AS DateTime2), 0, 6, N'admin@admin.com', 1)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (4, N'vanilla.jpg', N'/Uploads/Tempfiles/vanilla.jpg', N'image/jpeg', 5755, N'A jpg file, 5755 KB, uploaded on 11/30/2025 8:02:12 PM by user admin@admin.com associated with Recipe ID 4.', N'Frozen Treat', CAST(N'2025-11-30T20:02:12.8901343' AS DateTime2), 0, 4, N'admin@admin.com', 1)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (5, N'ceasarsalad.jpg', N'/Uploads/ApprovedFiles/ceasarsalad.jpg', N'image/jpeg', 15101, N'A jpg file, 15101 KB, uploaded on 11/30/2025 8:03:02 PM by user bruno@bruno.com associated with Recipe ID 3.', N'Crunchy and Delicious', CAST(N'2025-11-30T20:03:02.4671116' AS DateTime2), 1, 3, N'bruno@bruno.com', 1)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (6, N'chickenparm1.jpg', N'/Uploads/ApprovedFiles/chickenparm1.jpg', N'image/jpeg', 13416, N'A jpg file, 13416 KB, uploaded on 11/30/2025 8:03:26 PM by user bruno@bruno.com associated with Recipe ID 1.', N'Crunchy Goodness', CAST(N'2025-11-30T20:03:26.0276735' AS DateTime2), 1, 1, N'bruno@bruno.com', 1)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (7, N'chickenparm2.jpg', N'/Uploads/ApprovedFiles/chickenparm2.jpg', N'image/jpeg', 16597, N'A jpg file, 16597 KB, uploaded on 11/30/2025 8:03:42 PM by user bruno@bruno.com associated with Recipe ID 1.', N'Chicken Parm on a plate', CAST(N'2025-11-30T20:03:42.1362450' AS DateTime2), 1, 1, N'bruno@bruno.com', 0)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (8, N'chickenparm3.jpg', N'/Uploads/ApprovedFiles/chickenparm3.jpg', N'image/jpeg', 22804, N'A jpg file, 22804 KB, uploaded on 11/30/2025 8:03:56 PM by user bruno@bruno.com associated with Recipe ID 1.', N'Chicken Parm Ready To Eat', CAST(N'2025-11-30T20:03:56.7438385' AS DateTime2), 1, 1, N'bruno@bruno.com', 0)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (9, N'chickenparm4.jpg', N'/Uploads/ApprovedFiles/chickenparm4.jpg', N'image/jpeg', 15839, N'A jpg file, 15839 KB, uploaded on 11/30/2025 8:04:12 PM by user bruno@bruno.com associated with Recipe ID 1.', N'More Chicken Parm On a Plate', CAST(N'2025-11-30T20:04:12.1329280' AS DateTime2), 1, 1, N'bruno@bruno.com', 0)
GO
INSERT [dbo].[ImagesList] ([ID], [FileName], [FilePath], [FileType], [FileSize], [Description], [AltText], [UploadDateTime], [ImageStatus], [RecipeID], [OwnerEmail], [IsMainImage]) VALUES (10, N'steaksalad.jpg', N'/Uploads/ApprovedFiles/steaksalad.jpg', N'image/jpeg', 14809, N'A jpg file, 14809 KB, uploaded on 11/30/2025 8:04:31 PM by user bruno@bruno.com associated with Recipe ID 2.', N'Steak Salad', CAST(N'2025-11-30T20:04:31.4073314' AS DateTime2), 1, 2, N'bruno@bruno.com', 1)
GO
SET IDENTITY_INSERT [dbo].[ImagesList] OFF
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
