CREATE DATABASE IF NOT EXISTS gerenciamento;
USE gerenciamento;

CREATE TABLE carro (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100),
    modelo VARCHAR(100),
    cor VARCHAR(50),
    servico VARCHAR(100)
);
CREATE TABLE vaga (
    id INT AUTO_INCREMENT PRIMARY KEY,
    numero INT,
    status VARCHAR(20),
    horario DATETIME
);