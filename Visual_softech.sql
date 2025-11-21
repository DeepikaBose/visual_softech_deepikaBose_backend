---------------------------------------------------------

-- DATABASE

---------------------------------------------------------

CREATE DATABASE VisualSoftechDB;

GO

USE VisualSoftechDB;

GO

---------------------------------------------------------

-- 1. USER TABLE (FOR LOGIN)

---------------------------------------------------------

CREATE TABLE app_user (

    user_id INT IDENTITY PRIMARY KEY,

    username VARCHAR(50) NOT NULL UNIQUE,

    password_hash VARCHAR(200) NOT NULL

);

-- Default Login

INSERT INTO app_user (username, password_hash)

VALUES ('admin', 'admin123');   -- You can change

---------------------------------------------------------

-- 2. STATE TABLE

---------------------------------------------------------

CREATE TABLE state_name (

    state_id INT IDENTITY PRIMARY KEY,

    state_name VARCHAR(100) NOT NULL UNIQUE

);

-- Sample states

INSERT INTO state_name (state_name)

VALUES ('Maharashtra'), ('Gujarat'), ('Karnataka');

---------------------------------------------------------

-- 3. STUDENT MASTER TABLE

---------------------------------------------------------

CREATE TABLE student_master (

    student_id INT IDENTITY PRIMARY KEY,

    name VARCHAR(200) NOT NULL,

    age INT NOT NULL,

    dob DATE NOT NULL,

    address VARCHAR(MAX) NULL,

    state_id INT NOT NULL,

    phone VARCHAR(20) NOT NULL,

    photos VARCHAR(MAX) NULL,     -- stored as "file1.jpg;file2.png"

    created_at DATETIME DEFAULT GETDATE(),

    updated_at DATETIME NULL,

    FOREIGN KEY (state_id) REFERENCES state_name(state_id)

);

---------------------------------------------------------

-- 4. STUDENT DETAIL TABLE (SUBJECTS)

---------------------------------------------------------

CREATE TABLE student_detail (

    detail_id INT IDENTITY PRIMARY KEY,

    student_id INT NOT NULL,

    subject_name VARCHAR(200) NOT NULL,

    FOREIGN KEY (student_id) REFERENCES student_master(student_id)

        ON DELETE CASCADE

);

---------------------------------------------------------

-- SAMPLE TEST DATA (OPTIONAL)

---------------------------------------------------------

INSERT INTO student_master (name, age, dob, address, state_id, phone, photos)

VALUES ('Rohit Sharma', 20, '2004-01-01', 'Mumbai', 1, '9876543210', NULL);

INSERT INTO student_detail (student_id, subject_name)

VALUES (1, 'Maths'), (1, 'Science');