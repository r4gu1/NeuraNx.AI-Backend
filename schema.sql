-- Reference schema for the Task Tracker DB (SQLite).
-- This is generated/kept in sync with the EF Core model in
-- backend/TaskTracker.Api/Models and Data/AppDbContext.cs.
-- The actual schema is created/versioned via EF Core migrations
-- (backend/TaskTracker.Api/Migrations) — this file is a human-readable
-- snapshot for anyone reviewing the schema without running the app.

CREATE TABLE IF NOT EXISTS Projects (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Name        TEXT    NOT NULL,
    Description TEXT,
    CreatedAt   TEXT    NOT NULL
);

CREATE TABLE IF NOT EXISTS Tasks (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Title       TEXT    NOT NULL,
    Description TEXT,
    Status      TEXT    NOT NULL DEFAULT 'Todo',   -- Todo | Doing | Done
    Priority    TEXT    NOT NULL DEFAULT 'Medium',  -- Low | Medium | High
    DueDate     TEXT,
    ProjectId   INTEGER NOT NULL,
    CreatedAt   TEXT    NOT NULL,
    UpdatedAt   TEXT    NOT NULL,
    FOREIGN KEY (ProjectId) REFERENCES Projects (Id) ON DELETE CASCADE
);

-- Bonus: supports "filter by status, sort by due date" — the list endpoint's
-- main query pattern — without a full table scan + sort.
CREATE INDEX IF NOT EXISTS IX_Tasks_Status_DueDate ON Tasks (Status, DueDate);
