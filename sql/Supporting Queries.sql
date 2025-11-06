SELECT * FROM AspNetUsers;
SELECT * FROM CategoryList;
SELECT * FROM IngredientList;
SELECT * FROM RecipeList;
SELECT * FROM RecipeIngredient;

DELETE FROM CategoryList WHERE 1 = 1;
DELETE FROM IngredientList WHERE 1 = 1;
DELETE FROM RecipeList WHERE 1 = 1;

DBCC CHECKIDENT ('CategoryList', RESEED, 0);
DBCC CHECKIDENT ('IngredientList', RESEED, 0);
DBCC CHECKIDENT ('RecipeList', RESEED, 0);


INSERT INTO CategoryList (CategoryName, CategoryDescription, IsApproved)
VALUES
	('Americano', 'Everything and the kitchen sink.', 0),
    ('Breakfast', 'It’s brunch every day.', 0),
	('Chinese', 'Think burgers and fries but more.', 0),
	('Diner', 'Your favorite dishes Grandma never made you.', 0),
	('Italian', 'Your favorite dishes Grandma never made you.', 0),
	('Lounge', 'Hold the veggies.', 0),
	('Meat Lovers', 'Hold the veggies.', 0),
	('Mexican', 'How about a siesta.', 0),
	('Dessert', 'Yummy yum yum', 0),
	('Mongolian', null, 0);

INSERT INTO IngredientList (IngredientName, IngredientType, IsApproved)
VALUES
	('Celery', 'Vegetable', 0),
	('Cheese', 'Dairy', 0),
	('Chicken', 'Poultry', 0),
	('Eggs', 'Poultry', 0),
	('Milk', 'Dairy', 0),
	('Macaroni', 'Wheat', 0),
	('Mustard', 'Sauce', 0),
	('Pepper', 'Spice', 0),
	('Salt', 'Spice', 0);



INSERT INTO RecipeList (RecipeName, Instructions, Tips, Serving, PreparationTime, CookingTime, Temperature, Status, CategoryID)
VALUES
('Chicken Parm', 'Bread chicken, bake and slather with marinara and cheese.', 'Best served hot with pasta.', 2, 20, 30, 350, 0, 5),
('Steak Salad', 'Mix steak slices with greens and dressing.', 'Use medium-rare steak for best results.', 5, 25, 9, 500, 0, 7),
('Ceasar Salad', 'Combine lettuce, croutons, and dressing.', 'Add chicken for extra protein.', 4, 5, null, null, 0, 5),
('Vanilla Iced Cream', 'Cottage cheese, honey, vanilla extract', 'Blend chill and serve.', 1, 5, null, null, 0, 9),
('Chocolate Cake', 'Mix everything together and bake.', 'Use toothpick to check doneness.', 8, 25, 45, 350, 0, 9),
('Pudding Pops', 'Freeze your pudding.', 'Add chicken for extra protein.', 8, 2, null, null, 0, 9);

