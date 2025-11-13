USE mvc2025TermProject;
GO


SELECT * FROM AspNetUsers;
SELECT * FROM CategoryList;
SELECT * FROM IngredientList;
SELECT * FROM RecipeList;
SELECT * FROM RecipeIngredient;

DELETE FROM AspNetUsers
DELETE FROM CategoryList
DELETE FROM IngredientList
DELETE FROM RecipeList
DELETE FROM RecipeIngredient;

DBCC CHECKIDENT ('CategoryList', RESEED, 0);
DBCC CHECKIDENT ('IngredientList', RESEED, 0);
DBCC CHECKIDENT ('RecipeList', RESEED, 0);
DBCC CHECKIDENT ('RecipeList', RESEED, 0);

INSERT INTO AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount)
VALUES 
	('18e27bb3-e5d1-4843-a391-598f363a4fc7', 'bruno@bruno.com', 'BRUNO@BRUNO.COM', 'bruno@bruno.com', 'BRUNO@BRUNO.COM', 1, 'AQAAAAIAAYagAAAAEAojfdw1e3RowYnwBJU0seSrwlS3e1Ih1NuUX+QVcGOd5fJg1BiHcvESbYrmuCkjwA==', 'CR52MQ4OWMLTJTIMM3DRSDLFUW24PD6Z', 'd1d42012-7dc4-474a-aaff-4531565e6d37', null, 0, 0, null, 1, 0),
	('22e1fd3e-844c-4d9b-a93b-0802f1c06984', 'admin@admin.com', 'ADMIN@ADMIN.COM', 'admin@admin.com', 'ADMIN@ADMIN.COM', 1, 'AQAAAAIAAYagAAAAENNL8hSpZmxtf/vpg8DXK5dDb+hFYEsA3G3/zvRQNggfFs/+k0jFEFYM+VOZirEF3A==', 'OFDNZRMZTSWXS6RY3Q6QTOBGR463WZMJ', '69f02c00-5c96-4dee-8ea0-76c6fb75d7bf', null, 0, 0, null, 1, 0)


--INSERT INTO CategoryList (CategoryName, CategoryDescription, IsApproved)
--VALUES
--	('Americano', 'Everything and the kitchen sink.', 0),
--    ('Breakfast', 'It’s brunch every day.', 0),
--	('Chinese', 'Think burgers and fries but more.', 0),
--	('Diner', 'Your favorite dishes Grandma never made you.', 0),
--	('Italian', 'Your favorite dishes Grandma never made you.', 1),
--	('Lounge', 'Hold the veggies.', 0),
--	('Meat Lovers', 'Hold the veggies.', 1),
--	('Mexican', 'How about a siesta.', 0),
--	('Dessert', 'Yummy yum yum', 1),
--	('Mongolian', null, 0);

INSERT INTO CategoryList (PendingDescription, ApprovedCategoryName, ApprovedDescription, PendingCategoryName, Status)
VALUES
	('Good food, but more', 'Americano', 'Everything and the kitchen sink.', 'Americano', 2),
    (null, 'Breakfast', 'It’s brunch every day.', null, 1),
	(null, 'Chinese', 'Think burgers and fries but more.', null, 1),
	('Your favorite dishes Grandma never made you.', null, null, 'Diner', 0),
	('Delicious', 'Italian', 'Your favorite dishes Grandma never made you.', 'Italiano', 2),
	(null, 'Lounge', 'Hold the veggies.', null, 1),
	(null, 'Meat Lovers', 'Hold the veggies.', null, 1),
	(null, 'Mexican', 'How about a siesta.', null, 1),
	(null, 'Dessert', 'Yummy yum yum', null, 1),
	(null, null, null, 'Mongolian', 0);

INSERT INTO IngredientList (IngredientName, IngredientType, IsApproved)
VALUES
	('Celery', 'Vegetable', 0),
	('Cheese', 'Dairy', 0),
	('Chicken', 'Poultry', 0),
	('Eggs', 'Poultry', 1),
	('Milk', 'Dairy', 1),
	('Macaroni', 'Wheat', 0),
	('Mustard', 'Sauce', 0),
	('Pepper', 'Spice', 1),
	('Salt', 'Spice', 1);



INSERT INTO RecipeList (RecipeName, Instructions, Tips, Serving, PreparationTime, CookingTime, Temperature, CreationDate, Status, OwnerId, CategoryID)
VALUES
('Chicken Parm', 'Bread chicken, bake and slather with marinara and cheese.', 'Best served hot with pasta.', 2, 20, 30, 350, '2025-11-06 00:00:00.0000000', 0, '18e27bb3-e5d1-4843-a391-598f363a4fc7', 5),
('Steak Salad', 'Mix steak slices with greens and dressing.', 'Use medium-rare steak for best results.', 5, 25, 9, 500, '2025-11-06 00:00:00.0000000', 2, '18e27bb3-e5d1-4843-a391-598f363a4fc7', 7),
('Ceasar Salad', 'Combine lettuce, croutons, and dressing.', 'Add chicken for extra protein.', 4, 5, null, null, '2025-11-06 00:00:00.0000000', 2, '18e27bb3-e5d1-4843-a391-598f363a4fc7', 5),
('Vanilla Iced Cream', 'Cottage cheese, honey, vanilla extract', 'Blend chill and serve.', 1, 5, null, null, '2025-11-06 00:00:00.0000000', 0, '22e1fd3e-844c-4d9b-a93b-0802f1c06984', 9),
('Chocolate Cake', 'Mix everything together and bake.', 'Use toothpick to check doneness.', 8, 25, 45, 350, '2025-11-06 00:00:00.0000000', 2, '22e1fd3e-844c-4d9b-a93b-0802f1c06984', 9),
('Pudding Pops', 'Freeze your pudding.', 'Add chicken for extra protein.', 8, 2, null, null, '2025-11-06 00:00:00.0000000', 2, '22e1fd3e-844c-4d9b-a93b-0802f1c06984', 9);

INSERT INTO RecipeIngredient (RecipeID, IngredientID, Amount, Unit)
VALUES
('1', '2', '1', 'handful'),
('1', '3', '1', 'breast'),
('2', '8', '1', 'tsp'),
('2', '9', '1', 'tsp'),
('3', '8', '1', 'tsp'),
('3', '9', '1', 'tsp'),
('4', '5', '2', 'cups'),
('4', '9', '1', 'tsp'),
('5', '4', '3', null),
('5', '5', '1', 'cup'),
('6', '5', '1', 'cup'),
('6', '9', '1', 'tsp')

