USE mvc2025TermProject;
GO

SELECT Id, RecipeName, CategoryId, OwnerId 
FROM RecipeList;

SELECT Id, UserName 
FROM AspNetUsers;
SELECT Id, CategoryName 
FROM CategoryList;

SELECT *
FROM RecipeList;

UPDATE RecipeList 
SET Status = 2
WHERE ID = 3;

SELECT * FROM IngredientList;

UPDATE IngredientList
SET IsApproved = 1
WHERE ID = 1;
