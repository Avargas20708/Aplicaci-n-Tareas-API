BEGIN TRANSACTION;
CREATE TABLE "Tasks" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Tasks" PRIMARY KEY AUTOINCREMENT,
    "Title" TEXT NOT NULL,
    "Description" TEXT NOT NULL,
    "IsCompleted" INTEGER NOT NULL,
    CONSTRAINT "CK_Tasks_Description" CHECK (length(Description) <= 2000),
    CONSTRAINT "CK_Tasks_Status" CHECK (IsCompleted IN (0,1)),
    CONSTRAINT "CK_Tasks_Title" CHECK (length(trim(Title)) BETWEEN 1 AND 120)
);
INSERT INTO "Tasks" VALUES(1,'Entregar práctica programada','Proyecto probado: CRUD, validaciones, token y cliente Ajax.',0);
DELETE FROM "sqlite_sequence";
INSERT INTO "sqlite_sequence" VALUES('Tasks',2);
COMMIT;