CREATE TABLE IF NOT EXISTS Books (
    Id          INT AUTO_INCREMENT PRIMARY KEY,
    Title       VARCHAR(255)  NOT NULL,
    Description TEXT          NOT NULL,
    Author      VARCHAR(255)  NOT NULL,
    HeldById    INT           NOT NULL,
    CONSTRAINT FK_Books_Holders
        FOREIGN KEY (HeldById) REFERENCES Holders(Id)
        ON DELETE RESTRICT
        ON UPDATE CASCADE
);