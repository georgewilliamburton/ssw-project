/*
	DATE:		11/10/2025
	NAME:		Team03 - Term Project
	PURPOSE:	Supporting Queries for Categorylist of mvc2025TermProject
*/

USE mvc2025TermProject;
GO

SELECT * FROM CategoryList;
GO

INSERT INTO CategoryList (ApprovedCategoryName, PendingCategoryName, ApprovedDescription, PendingDescription)
VALUES 
('Americano','','Everything and the kitchen sink.',null),
(null, 'Breakfast',null, 'It’s brunch every day.'),
(null, 'Chinese',null,'Think burgers and fries but more.')
;
SELECT * FROM CategoryList;
GO
INSERT INTO CategoryList(ApprovedCategoryName, ApprovedDescription, Status)
VALUES
('Lunch', 'Much meal', 2),
('Lunch', 'Much meal', 1),
('Lunch', 'Much meal', 0),
('Lunch', 'Much meal', 3)

INSERT INTO CategoryList(PendingCategoryName, PendingDescription, Status)
VALUES
('')

UPDATE CategoryList SET ApprovedCategoryName='Main Courses', PendingCategoryName=null WHERE ID=14;
UPDATE CategoryList SET ApprovedCategoryName='Supper', PendingCategoryName=null WHERE ID=19;
UPDATE CategoryList SET ApprovedCategoryName='Breakfast', PendingCategoryName=null WHERE ID=20;