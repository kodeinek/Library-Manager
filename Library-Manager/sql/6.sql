CREATE TABLE IF NOT EXISTS BookCategories (
    BookId INT NOT NULL,
    CategoryId INT NOT NULL,
    PRIMARY KEY (BookId, CategoryId),
    CONSTRAINT FKBookCategoriesBooks FOREIGN KEY (BookId) REFERENCES Books(Id) ON DELETE CASCADE,
    CONSTRAINT FKBookCategoriesCategories FOREIGN KEY (CategoryId) REFERENCES Categories(Id) ON DELETE CASCADE
);