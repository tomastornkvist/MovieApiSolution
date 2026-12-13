DROP USER 'movie_test_user'@'%';

CREATE USER 'movie_test_user'@'%'
IDENTIFIED BY 'movie_test_password';

GRANT SELECT, INSERT, UPDATE, DELETE
ON movie_api_test.*
TO 'movie_test_user'@'%';

CREATE DATABASE movie_api_test;
USE movie_api_test;

CREATE TABLE movies
(
    id INT AUTO_INCREMENT PRIMARY KEY,
    title VARCHAR(200) NOT NULL,
    director VARCHAR(150) NOT NULL,
    release_year INT NOT NULL,
    CONSTRAINT chk_release_year CHECK (release_year >= 1888)
);

CREATE TABLE users
(
    id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(512) NOT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);
