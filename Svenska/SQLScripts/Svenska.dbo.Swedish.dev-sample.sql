-- Temporary Swedish rows for development.
-- Inserts only when dbo.Swedish is empty, so a later full upload is not mixed in.
-- French values are LesMots photo stems (dbo.French.French).
-- User marks follow the review screen: 0 none, 2 study, 3 study and known.

USE [Svenska];
GO

IF EXISTS (SELECT 1 FROM dbo.Swedish)
BEGIN
    PRINT 'dbo.Swedish already has rows. Dev sample was not inserted.';
    RETURN;
END

INSERT INTO dbo.Swedish
    (IDNum, Infinitive, Swedish, sLevel, English, French, IPA, Definition, Antonym, WFunc, Tense, AuxFunc, ExFunc, SPhrase, EPhrase, User1, User2, User3, User4, User5, Memo, Frequency)
VALUES
    (1,  NULL, N'katt',    1, N'cat',    N'chat',    N'kat',   N'a domestic cat',        N'hund',  N'U', NULL, N'A', N'A', N'Katten sitter.', N'The cat is sitting.', 2, 0, 0, 0, 0, N'Temporary development sample', 10),
    (2,  NULL, N'hund',    1, N'dog',    N'chien',   N'hund',  N'a domestic dog',        N'katt',  N'U', NULL, N'A', N'A', NULL, NULL, 3, 0, 0, 0, 0, NULL, 20),
    (3,  NULL, N'hus',     1, N'house',  N'maison',  N'hus',   N'a building people live in', NULL, N'U', NULL, N'<', NULL, N'Huset är stort.', N'The house is big.', 0, 2, 0, 0, 0, NULL, 30),
    (4,  NULL, N'vatten',  1, N'water',  N'eau',     NULL,     NULL,                     NULL,     N'U', NULL, NULL, NULL, NULL, NULL, 0, 2, 0, 0, 0, NULL, 40),
    (5,  NULL, N'bröd',    1, N'bread',  N'pain',    NULL,     NULL,                     NULL,     N'U', NULL, N'é', NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, 50),
    (6,  NULL, N'bok',     1, N'book',   N'livre',   N'buk',   N'a written or printed work', NULL, N'U', NULL, NULL, NULL, N'Jag har en bok.', N'I have a book.', 2, 0, 0, 0, 0, NULL, 15),
    (7,  NULL, N'man',     1, N'man',    N'homme',   NULL,     N'an adult male person',  NULL,     N'U', NULL, NULL, NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, NULL),
    (8,  NULL, N'kvinna',  1, N'woman',  N'femme',   NULL,     N'an adult female person', NULL,    N'U', NULL, NULL, NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, NULL),
    (9,  NULL, N'barn',    1, N'child',  N'enfant',  NULL,     NULL,                     NULL,     N'U', NULL, NULL, NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, 25),
    (10, NULL, N'bil',     1, N'car',    N'voiture', NULL,     NULL,                     NULL,     N'U', NULL, N't', N't', NULL, NULL, 0, 0, 0, 0, 0, NULL, NULL),
    (11, NULL, N'träd',    2, N'tree',   N'arbre',   NULL,     NULL,                     NULL,     N'U', NULL, NULL, NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, NULL),
    (12, NULL, N'sol',     2, N'sun',    N'soleil',  NULL,     NULL,                     NULL,     N'U', NULL, N'W', NULL, N'Solen skiner.', N'The sun is shining.', 0, 0, 0, 0, 0, NULL, 60),
    (13, NULL, N'blomma',  2, N'flower', N'fleur',   NULL,     NULL,                     NULL,     N'U', NULL, NULL, NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, NULL),
    (14, NULL, N'äpple',   2, N'apple',  N'pomme',   NULL,     NULL,                     NULL,     N'U', NULL, N'é', NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, NULL),
    (15, NULL, N'dörr',    2, N'door',   N'porte',   NULL,     NULL,                     NULL,     N'U', NULL, N'<', NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, NULL),
    (16, NULL, N'stor',    1, N'big',    NULL,       NULL,     NULL,                     N'liten', N'J', NULL, NULL, NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, 5),
    (17, NULL, N'liten',   1, N'small',  NULL,       NULL,     NULL,                     N'stor',  N'J', NULL, NULL, NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, 6),
    (18, NULL, N'röd',     2, N'red',    NULL,       NULL,     NULL,                     NULL,     N'J', NULL, N'C', N'C', NULL, NULL, 0, 0, 0, 0, 0, NULL, NULL),
    (19, NULL, N'blå',     2, N'blue',   NULL,       NULL,     NULL,                     NULL,     N'J', NULL, N'C', NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, NULL),
    (20, NULL, N'hej',     1, N'hello',  NULL,       N'hej',   NULL,                     NULL,     N'Y', NULL, NULL, NULL, NULL, NULL, 3, 0, 0, 0, 0, NULL, 1),
    (21, NULL, N'ja',      1, N'yes',    NULL,       NULL,     NULL,                     N'nej',   N'Y', NULL, NULL, NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, 2),
    (22, NULL, N'nej',     1, N'no',     NULL,       NULL,     NULL,                     N'ja',    N'N', NULL, NULL, NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, 3),
    (23, NULL, N'och',     1, N'and',    NULL,       NULL,     NULL,                     NULL,     N'C', NULL, NULL, NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, 4),
    (24, NULL, N'i',       1, N'in',     NULL,       NULL,     NULL,                     NULL,     N'P', NULL, NULL, NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, 7),
    (25, NULL, N'jag',     1, N'I',      NULL,       N'jag',   N'first person singular', NULL,     N'O', NULL, NULL, NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, 8),
    (26, NULL, N'idag',    3, N'today',  NULL,       NULL,     NULL,                     NULL,     N'B', NULL, N'T', NULL, NULL, NULL, 2, 0, 0, 0, 0, NULL, NULL),
    (27, NULL, N'inte',    2, N'not',    NULL,       NULL,     NULL,                     NULL,     N'N', NULL, NULL, NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, 9),
    (28, N'vara', N'vara', 2, N'to be',  NULL,       NULL,     NULL,                     NULL,     N'V', N'I', N'V', NULL, NULL, NULL, 2, 0, 0, 0, 0, NULL, 11),
    (29, N'vara', N'är',   2, N'is, are', NULL,      N'er',    N'present of vara',       NULL,     N'V', N'N', N'V', NULL, N'Jag är här.', N'I am here.', 0, 0, 0, 0, 0, NULL, 12),
    (30, N'vara', N'var',  3, N'was, were', NULL,    NULL,     N'past of vara',          NULL,     N'V', N'P', N'V', NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, NULL),
    (31, N'gå',   N'gå',   3, N'to go, to walk', NULL, NULL,   NULL,                     NULL,     N'V', N'I', N'V', N't', NULL, NULL, 0, 3, 0, 0, 0, NULL, NULL),
    (32, N'gå',   N'går',  3, N'goes, walks', NULL,  NULL,     N'present of gå',         NULL,     N'V', N'N', N'V', NULL, NULL, NULL, 0, 0, 0, 0, 0, NULL, NULL);
GO

SELECT COUNT(*) AS DevRows FROM dbo.Swedish;
GO
