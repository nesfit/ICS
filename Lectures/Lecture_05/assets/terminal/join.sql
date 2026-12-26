CREATE TABLE Recipes (Id TEXT PRIMARY KEY, Name TEXT NOT NULL, Duration INTEGER NOT NULL);
CREATE TABLE Ingredients (Id TEXT PRIMARY KEY, Name TEXT NOT NULL UNIQUE);
CREATE TABLE RecipeIngredient (Id TEXT PRIMARY KEY, RecipeId TEXT NOT NULL REFERENCES Recipes, IngredientId TEXT NOT NULL REFERENCES Ingredients, Amount INTEGER NOT NULL, Unit TEXT NOT NULL);
INSERT INTO Recipes VALUES ('r1', 'Lemonade', 300), ('r2', 'Soup', 1800);
INSERT INTO Ingredients VALUES ('i1', 'Lemon'), ('i2', 'Water');
INSERT INTO RecipeIngredient VALUES ('e1', 'r1', 'i1', 3, 'Pieces'), ('e2', 'r1', 'i2', 500, 'Ml'), ('e3', 'r2', 'i2', 1000, 'Ml');
