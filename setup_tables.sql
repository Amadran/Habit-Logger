CREATE TABLE IF NOT EXISTS users (
    id       		SERIAL PRIMARY KEY,
    username 		TEXT NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS habits (
	id				SERIAL PRIMARY KEY,
	name			TEXT NOT NULL,
	description		TEXT,
	type			INT NOT NULL	-- enum int values from adonet_practice.Habit.HabitType
);

CREATE TABLE IF NOT EXISTS habit_records (
	id				SERIAL PRIMARY KEY,
	habit_id		INT NOT NULL REFERENCES habits(id),
	user_id			INT NOT NULL REFERENCES users(id),
	notes			TEXT,
	ts				TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
