USE mvc2025TermProject;
GO


SELECT * FROM AspNetRoleClaims;
SELECT * FROM AspNetRoles;
SELECT * FROM AspNetUserClaims;
SELECT * FROM AspNetUserLogins;
SELECT * FROM AspNetUserRoles;
SELECT * FROM AspNetUserTokens;

SELECT * FROM AspNetUsers;

SELECT * FROM CategoryList;
SELECT * FROM IngredientList;
SELECT * FROM RecipeList;
SELECT * FROM RecipeIngredient;
SELECT * FROM ImagesList;

UPDATE ImagesList
SET FilePath = '/Uploads/ApprovedFiles/' + FileName
WHERE FilePath LIKE '/Uploads/TempFiles/%';

UPDATE ImagesList
SET FilePath = '/Uploads/Tempfiles/' + FileName
WHERE FileName LIKE 'vanilla.jpg'

UPDATE ImagesList
SET ImageStatus = 0 WHERE FileName LIKE 'jello.jpg'

UPDATE RecipeList SET Status = 0 WHERE RecipeName = 'Vanilla Iced Cream'

--DELETE FROM RecipeIngredient;
--DELETE FROM RecipeList
--DELETE FROM CategoryList
--DELETE FROM IngredientList
--DELETE FROM AspNetUsers
--DELETE FROM ImagesList;
--DELETE FROM ImagesList WHERE FileSize = 180000;
--UPDATE ImagesList SET FilePath = '/Uploads/TempFiles/chickenparm3.jpg' WHERE FileSize = '180000';
UPDATE RecipeList SET Status = 2 WHERE ID = 13;
UPDATE ImagesList SET ImageStatus = 1 WHERE ID = 31;
UPDATE ImagesList SET IsMainImage = 1 WHERE ID = 31;

DBCC CHECKIDENT ('CategoryList', RESEED, 0);
DBCC CHECKIDENT ('IngredientList', RESEED, 0);
DBCC CHECKIDENT ('RecipeList', RESEED, 0);
DBCC CHECKIDENT ('RecipeIngredient', RESEED, 0);

INSERT INTO AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount)
VALUES 
	('18e27bb3-e5d1-4843-a391-598f363a4fc7', 'bruno@bruno.com', 'BRUNO@BRUNO.COM', 'bruno@bruno.com', 'BRUNO@BRUNO.COM', 1, 'AQAAAAIAAYagAAAAEAojfdw1e3RowYnwBJU0seSrwlS3e1Ih1NuUX+QVcGOd5fJg1BiHcvESbYrmuCkjwA==', 'CR52MQ4OWMLTJTIMM3DRSDLFUW24PD6Z', 'd1d42012-7dc4-474a-aaff-4531565e6d37', null, 0, 0, null, 1, 0),
	('22e1fd3e-844c-4d9b-a93b-0802f1c06984', 'admin@admin.com', 'ADMIN@ADMIN.COM', 'admin@admin.com', 'ADMIN@ADMIN.COM', 1, 'AQAAAAIAAYagAAAAENNL8hSpZmxtf/vpg8DXK5dDb+hFYEsA3G3/zvRQNggfFs/+k0jFEFYM+VOZirEF3A==', 'OFDNZRMZTSWXS6RY3Q6QTOBGR463WZMJ', '69f02c00-5c96-4dee-8ea0-76c6fb75d7bf', null, 0, 0, null, 1, 0);

INSERT INTO CategoryList (PendingDescription, ApprovedCategoryName, ApprovedDescription, PendingCategoryName, OwnerId)
VALUES
	('Good food, but more', 'Americano', 'Everything and the kitchen sink.', 'Americano', '18e27bb3-e5d1-4843-a391-598f363a4fc7'),
    (null, 'Breakfast', 'It’s brunch every day.', null, '18e27bb3-e5d1-4843-a391-598f363a4fc7'),
	(null, 'Chinese', 'Think burgers and fries but more.', null, '22e1fd3e-844c-4d9b-a93b-0802f1c06984'),
	('Your favorite dishes Grandma never made you.', null, null, 'Diner', '18e27bb3-e5d1-4843-a391-598f363a4fc7'),
	('Delicious', 'Italian', 'Your favorite dishes Grandma never made you.', 'Italiano', '22e1fd3e-844c-4d9b-a93b-0802f1c06984'),
	(null, 'Lounge', 'Hold the veggies.', null, '18e27bb3-e5d1-4843-a391-598f363a4fc7'),
	(null, 'Meat Lovers', 'Hold the veggies.', null, '22e1fd3e-844c-4d9b-a93b-0802f1c06984'),
	(null, 'Mexican', 'How about a siesta.', null, '22e1fd3e-844c-4d9b-a93b-0802f1c06984'),
	(null, 'Dessert', 'Yummy yum yum', null,'18e27bb3-e5d1-4843-a391-598f363a4fc7'),
	(null, null, null, 'Mongolian', '22e1fd3e-844c-4d9b-a93b-0802f1c06984');

INSERT INTO IngredientList (ApprovedIngredientName, ApprovedIngredientType, ApprovedDescription, PendingIngredientName, PendingIngredientType, PendingDescription, OwnerId)
VALUES
	('Celery', 'Vegetable','All Vegetables', null, null, null, '18e27bb3-e5d1-4843-a391-598f363a4fc7'),
	('Carrot', 'Vegetable', 'All Vegetables', null, null, null, '18e27bb3-e5d1-4843-a391-598f363a4fc7'),
	('Onion', 'Vegetable', 'All Vegetables', null, null, null, '22e1fd3e-844c-4d9b-a93b-0802f1c06984'),
	(null, null, null, 'Potatoe', 'Vegetable', 'Veggie', '22e1fd3e-844c-4d9b-a93b-0802f1c06984'),
	('Cheese', 'Dairy', 'All Diary', null, null, null, '18e27bb3-e5d1-4843-a391-598f363a4fc7'),
	('Chicken', 'Poultry', 'All Meats', null, null, null, '22e1fd3e-844c-4d9b-a93b-0802f1c06984'),
	('Steak', 'Beef','All Meats', null, null, null, '22e1fd3e-844c-4d9b-a93b-0802f1c06984'),
	('Hamburger', 'Beef', 'All Meats', 'Ground Beef', 'Protein', 'All Protein', '18e27bb3-e5d1-4843-a391-598f363a4fc7'),
	('Eggs', 'Poultry', 'All Poultry', 'Egg', 'Protein', 'All Protein', '22e1fd3e-844c-4d9b-a93b-0802f1c06984'),
	('Milk', 'Dairy', 'All Diary', null, null, null, '22e1fd3e-844c-4d9b-a93b-0802f1c06984'),
	(null, null, null, 'Macaroni', 'Wheat', null, '22e1fd3e-844c-4d9b-a93b-0802f1c06984'),
	('Pepper', 'Spice', null, null, null, null, '18e27bb3-e5d1-4843-a391-598f363a4fc7'),
	('Salt', 'Spice', null, null, null, null, '22e1fd3e-844c-4d9b-a93b-0802f1c06984'),
	('Sugar', 'Spice', 'All Spices', 'Sugar', 'Sweetener', 'All Sweets', '22e1fd3e-844c-4d9b-a93b-0802f1c06984'),
	('Flour', 'Wheat', 'All wheat', null, null, null, '18e27bb3-e5d1-4843-a391-598f363a4fc7');


INSERT INTO RecipeList (RecipeName, Instructions, Tips, Serving, PreparationTime, CookingTime, Temperature, CreationDate, Status, OwnerId, CategoryID)
VALUES
('Chicken Parm', 'Bread chicken, bake and slather with marinara and cheese.', 'Best served hot with pasta.', 2, 20, 30, 350, '2025-11-06 00:00:00.0000000', 0, '18e27bb3-e5d1-4843-a391-598f363a4fc7', 5),
('Steak Salad', 'Mix steak slices with greens and dressing.', 'Use medium-rare steak for best results.', 5, 25, 9, 500, '2025-11-06 00:00:00.0000000', 2, '18e27bb3-e5d1-4843-a391-598f363a4fc7', 7),
('Ceasar Salad', 'Combine lettuce, croutons, and dressing.', 'Add chicken for extra protein.', 4, 5, null, null, '2025-11-06 00:00:00.0000000', 2, '18e27bb3-e5d1-4843-a391-598f363a4fc7', 5),
('Vanilla Iced Cream', 'Cottage cheese, honey, vanilla extract', 'Blend chill and serve.', 1, 5, null, null, '2025-11-06 00:00:00.0000000', 0, '22e1fd3e-844c-4d9b-a93b-0802f1c06984', 9),
('Chocolate Cake', 'Mix everything together and bake.', 'Use toothpick to check doneness.', 8, 25, 45, 350, '2025-11-06 00:00:00.0000000', 2, '22e1fd3e-844c-4d9b-a93b-0802f1c06984', 9),
('Pudding Pops', 'Freeze your pudding.', 'Add chicken for extra protein.', 8, 2, null, null, '2025-11-06 00:00:00.0000000', 2, '22e1fd3e-844c-4d9b-a93b-0802f1c06984', 9),
('Mac and Cheese', 'Boil pasta, make cheese sauce, combine and bake.', 'Add breadcrumbs on top for crunch.', 8, 15, 30, 350, '2025-11-06 00:00:00.0000000', 0, '22e1fd3e-844c-4d9b-a93b-0802f1c06984', 5);

INSERT INTO RecipeIngredient (RecipeID, IngredientID, Amount, Unit)
VALUES
(1, 6, '1', 'breast'),
(1, 5, '1.5', 'cup'),
(2, 7, '1', 'steak'),
(2, 1, '1', 'stalk'),
(3, 9, '1', 'whole'),
(3, 5, '.5', 'cup'),
(3, 12, '.25', 'tsp'),
(4, 5, '2', 'cup'),
(4, 15, '2.5', 'tbsp');

INSERT INTO ImagesList (FileName, FilePath, FileType, FileSize, Description, AltText, RecipeID, UploadDateTime, ImageStatus, OwnerEmail, IsMainImage)
VALUES
    ('chickenparm1.jpg', '/Uploads/TempFiles/chickenparm1.jpg', 'image/jpeg', 150000, 'A jpg file, 150000 KB, uploaded on 11/28/2025 1:52:41 AM by user bruno@bruno.com associated with Recipe ID 1.', 'Golden crispy chicken parmesan topped with melted cheese and marinara sauce', 1, '2025-11-28 01:52:41.0977373', 0, 'bruno@bruno.com', 1),
    ('chickenparm2.jpg', '/Uploads/TempFiles/chickenparm2.jpg', 'image/jpeg', 120000, 'A jpg file, 120000 KB, uploaded on 11/28/2025 1:53:41 AM by user bruno@bruno.com associated with Recipe ID 1.', 'Side angle showing layers of breaded chicken, sauce, and cheese', 1, '2025-11-28 01:53:41.0977373', 0, 'bruno@bruno.com', 0),
    ('steaksalad1.jpg', '/Uploads/TempFiles/steaksalad1.jpg', 'image/jpeg', 180000, 'A jpg file, 180000 KB, uploaded on 11/28/2025 1:54:41 AM by user bruno@bruno.com associated with Recipe ID 2.', 'Fresh green salad topped with medium-rare sliced steak', 1, '2025-11-28 01:54:41.0977373', 1, 'bruno@bruno.com', 1),
    ('steaksalad2.jpg', '/Uploads/TempFiles/steaksalad2.jpg', 'image/jpeg', 95000, 'A jpg file, 95000 KB, uploaded on 11/28/2025 1:54:41 AM by user bruno@bruno.com associated with Recipe ID 2.', 'Close-up of perfectly seared steak slices with pink center', 1, '2025-11-28 01:55:41.0977373', 1, 'bruno@bruno.com', 0);




--INSERT INTO CategoryList (PendingDescription, ApprovedCategoryName, ApprovedDescription, PendingCategoryName, Status)
--VALUES
--	(null, 'Americano', 'Everything and the kitchen sink.', null, 1)

--INSERT INTO IngredientList (ApprovedIngredientName, ApprovedIngredientType, PendingIngredientName, PendingIngredientType, Status)
--VALUES
--	('Celery', 'Vegetable', null, null, 1)

UPDATE AspNetUsers SET LockoutEnd = null

--UPDATE RecipeList SET Status = 2 WHERE ID = 1;
--UPDATE CategoryList SET ApprovedCategoryName = 'SeaFood', PendingCategoryName=null WHERE ID = 7;
--UPDATE IngredientList SET ApprovedIngredientName = 'SeaFood', PendingIngredientName=null WHERE ID = 7;