<?php
declare(strict_types=1);

if (session_status() === PHP_SESSION_NONE) {
    session_start();
}

date_default_timezone_set('Asia/Singapore');

const DB_HOST = '127.0.0.1';
const DB_PORT = 3306;
const DB_NAME = 'integrated_school_enrollment';
const DB_USER = 'root';
const DB_PASS = '';

function portal_db(): PDO
{
    static $pdo = null;

    if ($pdo instanceof PDO) {
        return $pdo;
    }

    $host = getenv('ISES_DB_SERVER') ?: DB_HOST;
    $port = (int) (getenv('ISES_DB_PORT') ?: DB_PORT);
    $name = getenv('ISES_DB_NAME') ?: DB_NAME;
    $user = getenv('ISES_DB_USER') ?: DB_USER;
    $pass = getenv('ISES_DB_PASSWORD') ?: DB_PASS;

    $dsn = sprintf('mysql:host=%s;port=%d;dbname=%s;charset=utf8mb4', $host, $port, $name);

    $pdo = new PDO($dsn, $user, $pass, [
        PDO::ATTR_ERRMODE => PDO::ERRMODE_EXCEPTION,
        PDO::ATTR_DEFAULT_FETCH_MODE => PDO::FETCH_ASSOC,
    ]);

    return $pdo;
}
