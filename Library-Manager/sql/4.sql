INSERT INTO Holders (Name, Surname, Email, Password, Login, Admin)
VALUES
  ('Library', 'Main', 'library@example.com', 'librarypass', 'library', 1),
  ('Jan', 'Kowalski', 'jan@example.com', 'janpass', 'jan', 0);

INSERT INTO Books (Title, Description, Author, HeldById)
VALUES
  ('Pierwsza książka', 'Opis 1', 'Autor 1', 1),
  ('Druga książka', 'Opis 2', 'Autor 2', 2);