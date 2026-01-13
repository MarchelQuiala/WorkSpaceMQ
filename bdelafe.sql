CREATE DATABASE dbelafe;


CREATE TABLE Funcionarios (
    FuncionarioID INT IDENTITY PRIMARY KEY,
    Nome VARCHAR(150) NOT NULL,
    Telefone VARCHAR(20),
    Email VARCHAR(100),
    Endereco VARCHAR(200),
    Cargo VARCHAR(100),
    DataCadastro DATETIME DEFAULT GETDATE()
);

CREATE TABLE Clientes (
    ClienteID INT IDENTITY PRIMARY KEY,
    Nome VARCHAR(150) NOT NULL,
    Telefone VARCHAR(20),
    Email VARCHAR(100),
    Endereco VARCHAR(200),
    DataCadastro DATETIME DEFAULT GETDATE()
);
CREATE TABLE Fornecedores (
    FornecedorID INT IDENTITY PRIMARY KEY,
    Nome VARCHAR(150) NOT NULL,
    Telefone VARCHAR(20),
    Email VARCHAR(100),
    Endereco VARCHAR(200),
    DataCadastro DATETIME DEFAULT GETDATE()
);
CREATE TABLE Produtos (
    ProdutoID INT IDENTITY PRIMARY KEY,
    Nome VARCHAR(150) NOT NULL,
    Descricao VARCHAR(255),
    PrecoVenda DECIMAL(10,2) NOT NULL,
    Estoque INT DEFAULT 0,
    CategoriaID INT,
    DataCadastro DATETIME DEFAULT GETDATE()
);
CREATE TABLE Categorias (
    CategoriaID INT IDENTITY PRIMARY KEY,
    Nome VARCHAR(100) NOT NULL
);
CREATE TABLE ProdutoFornecedor (
    ProdutoFornecedorID INT IDENTITY PRIMARY KEY,
    ProdutoID INT NOT NULL,
    FornecedorID INT NOT NULL,
    PrecoCompra DECIMAL(10,2),
    FOREIGN KEY (ProdutoID) REFERENCES Produtos(ProdutoID),
    FOREIGN KEY (FornecedorID) REFERENCES Fornecedores(FornecedorID)
);
CREATE TABLE Vendas (
    VendaID INT IDENTITY PRIMARY KEY,
    ClienteID INT,
    FuncionarioID INT,
    DataVenda DATETIME DEFAULT GETDATE(),
    Total DECIMAL(10,2),
    Status VARCHAR(20) DEFAULT 'Concluída',
    FOREIGN KEY (ClienteID) REFERENCES Clientes(ClienteID),
    FOREIGN KEY (FuncionarioID) REFERENCES Funcionarios(FuncionarioID)
);
CREATE TABLE ItensVenda (
    ItemVendaID INT IDENTITY PRIMARY KEY,
    VendaID INT NOT NULL,
    ProdutoID INT NOT NULL,
    Quantidade INT NOT NULL,
    PrecoUnitario DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (VendaID) REFERENCES Vendas(VendaID),
    FOREIGN KEY (ProdutoID) REFERENCES Produtos(ProdutoID)
);
CREATE TABLE Pagamentos (
    PagamentoID INT IDENTITY PRIMARY KEY,
    VendaID INT NOT NULL,
    Metodo VARCHAR(50),  -- dinheiro, multicaixa, transferência, etc.
    Valor DECIMAL(10,2) NOT NULL,
    DataPagamento DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (VendaID) REFERENCES Vendas(VendaID)
);
CREATE TABLE Encomendas (
    EncomendaID INT IDENTITY PRIMARY KEY,
    ClienteID INT,
    ProdutoID INT,
    Quantidade INT NOT NULL,
    DataEncomenda DATETIME DEFAULT GETDATE(),
    DataEntrega DATE,
    Status VARCHAR(20) DEFAULT 'Pendente',
    FOREIGN KEY (ClienteID) REFERENCES Clientes(ClienteID),
    FOREIGN KEY (ProdutoID) REFERENCES Produtos(ProdutoID)
);
CREATE TABLE EstoqueMovimentos (
    MovimentoID INT IDENTITY PRIMARY KEY,
    ProdutoID INT NOT NULL,
    Tipo VARCHAR(20) NOT NULL,   -- ENTRADA ou SAIDA
    Quantidade INT NOT NULL,
    Origem VARCHAR(100),         -- Venda, Encomenda, Ajuste, Compra...
    DataMovimento DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (ProdutoID) REFERENCES Produtos(ProdutoID)
);
CREATE TABLE Compras (
    CompraID INT IDENTITY PRIMARY KEY,
    FornecedorID INT,
    DataCompra DATETIME DEFAULT GETDATE(),
    Total DECIMAL(10,2),
    FOREIGN KEY (FornecedorID) REFERENCES Fornecedores(FornecedorID)
);
CREATE TABLE ItensCompra (
    ItemCompraID INT IDENTITY PRIMARY KEY,
    CompraID INT NOT NULL,
    ProdutoID INT NOT NULL,
    Quantidade INT NOT NULL,
    PrecoUnitario DECIMAL(10,2),
    FOREIGN KEY (CompraID) REFERENCES Compras(CompraID),
    FOREIGN KEY (ProdutoID) REFERENCES Produtos(ProdutoID)
);
CREATE TABLE Usuarios (
    UsuarioID INT IDENTITY PRIMARY KEY,
    FuncionarioID INT,
    Username VARCHAR(50) UNIQUE,
    SenhaHash VARCHAR(255),
    NivelAcesso VARCHAR(50),  -- admin, vendedor, gerente
    FOREIGN KEY (FuncionarioID) REFERENCES Funcionarios(FuncionarioID)
);

INSERT INTO Clientes (Nome, Telefone, Email, Endereco, DataCadastro)
VALUES ('Maria João' , '923456789','mariajoao@gmail.com','Rua Direita- Luanda', GETDATE() ),
       ('Ana paula' , '945456776','anapaula@gmail.com','Rua Calemba- Luanda', GETDATE() ),
        ('José Manuel' , '955456776','josemanuel@gmail.com','Benfica- Luanda', GETDATE() );


        SELECT*
        FROM EstoqueMovimentos;

        INSERT INTO Produtos (Nome, Descricao, PrecoVenda, Estoque, CategoriaID, DataCadastro)
VALUES 
('Perfume Rosa', 'Perfume feminino de rosa', 25.50, 10, 1, GETDATE()),
('Creme Hidratante', 'Creme corporal 200ml', 15.00, 15, 1, GETDATE());

 SELECT*
        FROM Clientes;  
         SELECT*
        FROM Produtos; 
        
        
 SELECT*
        FROM EstoqueMovimentos;

        SELECT * FROM Categorias WHERE CategoriaID = 3;

        INSERT INTO Categorias (Nome)
VALUES ('Perfumes e Cosméticos');


SELECT CategoriaID, Nome FROM Categorias;

INSERT INTO Produtos (Nome, Descricao, PrecoVenda, Estoque, CategoriaID, DataCadastro)
VALUES ('Loção Corporal', 'Loção hidratante 250ml', 30.00, 20, 1, GETDATE()),
       ('Calçados', 'sapatos bicofino tamanho 35', 45.00, 15,2, GETDATE());

SELECT * FROM Categorias;


INSERT INTO Categorias (Nome) VALUES
('Perfumaria'),
('Calçados'),
('Cosméticos'),
('Roupas');


INSERT INTO Produtos (Nome, Descricao, PrecoVenda, Estoque, CategoriaID, DataCadastro)
VALUES ('Calçados', 'sapatos bicofino tamanho 35', 45.00, 15,3, GETDATE());

SELECT * FROM dbo.Produtos;

ALTER TABLE Fornecedores
ADD Email NVARCHAR(100);

SELECT * FROM Pagamentos;

ALTER TABLE Vendas
DROP CONSTRAINT ConstraintName;

ALTER TABLE Compras
ADD Status NVARCHAR(20) DEFAULT 'Pendente';



SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE';

ALTER TABLE Fornecedores
ADD CONSTRAINT UQ_Fornecedores_Telefone UNIQUE (Telefone);

ALTER TABLE Produtos
ADD FornecedorID INT;


ALTER TABLE Fornecedores
ADD CONSTRAINT UQ_Fornecedores_Email UNIQUE (Email);

ALTER TABLE Produtos
ADD CONSTRAINT FK_Produtos_Fornecedores
FOREIGN KEY (FornecedorID) REFERENCES Fornecedores(Id);


EXEC sp_columns Fornecedores;

INSERT INTO Fornecedores (FornecedorID,Nome, Email, Telefone, Endereco, DataCadastro)
VALUES 
(1,'Fornecedor Centra', 'centra@fornecedor.com', '929800111', 'Luanda - Maianga', GETDATE()),
(2,'Distribuidora Luro', 'luro@fornecedor.com', '924870222', 'Luanda - Talatona', GETDATE()),
(8,'Fornecedor Primiu', 'primium@fornecedor.com', '925240333', 'Luanda - Kilamba', GETDATE()),
(10,'Fornecedor Prifi', 'prifi@fornecedor.com', '923440333', 'Luanda - Kilamba', GETDATE());

UPDATE Produtos
SET FornecedorID = 1
WHERE ProdutoID IN (1, 2, 8, 12, 13);

UPDATE Produtos
SET FornecedorID = 3
WHERE ProdutoID IN (4, 5, 6);

UPDATE Produtos
SET FornecedorID = 2
WHERE ProdutoID = 11;


SELECT ProdutoID, Nome, FornecedorID
FROM Prod


-- 1️⃣ Atualizar registros antigos
UPDATE Compras
SET Status = 'Pendente'
WHERE Status IS NULL;

UPDATE Vendas
SET Status = 'Pendente'
WHERE Status IS NULL;

-- 2️⃣ Definir valor padrão para novas compras e vendas
ALTER TABLE Compras
ADD CONSTRAINT DF_Compra_Status DEFAULT 'Pendente' FOR Status;

ALTER TABLE Vendas
ADD CONSTRAINT DF_Venda_Status DEFAULT 'Pendente' FOR Status;


-- Substitua Venda pelo nome da sua tabela
SELECT name, object_definition(default_object_id) AS Definition
FROM sys.columns
WHERE object_id = OBJECT_ID('Venda')
  AND name = 'Status';


  SELECT name, type_desc
FROM sys.objects
WHERE parent_object_id = OBJECT_ID('Venda')
AND parent_column_id = (
    SELECT column_id
    FROM sys.columns
    WHERE object_id = OBJECT_ID('Venda')
    AND name = 'Status'
);


ALTER TABLE Vendas
DROP CONSTRAINT ConstraintName;



-- 1️⃣ Preencher Status NULL com 'Pendente'
UPDATE Compras
SET Status = 'Pendente'
WHERE Status IS NULL;

-- 2️⃣ Verificar FornecedorID inválido ou NULL
-- Se todos os FornecedorID 3 e 5 existem, podemos manter
-- Se algum estiver NULL ou inválido, atribuir um Fornecedor válido (ex.: 1)
UPDATE Compras
SET FornecedorID = 1
WHERE FornecedorID IS NULL;

-- 3️⃣ Itens das compras (se houver registros NULL, inserir algum item fake ou corrigir)
-- Para evitar erro, recomendamos remover compras sem itens válidos
DELETE FROM Compras
WHERE CompraID NOT IN (SELECT DISTINCT CompraID FROM ItensCompra);


ALTER TABLE Pagamentos
ADD CompraID INT NULL;

ALTER TABLE Pagamentos
ADD CONSTRAINT FK_Pagamentos_Compras
FOREIGN KEY (CompraID) REFERENCES Compras(CompraID);

 SELECT*
        FROM Compras;

        ALTER TABLE Pagamentos
ADD CONSTRAINT FK_Pagamentos_Compras
FOREIGN KEY (CompraID) REFERENCES Compras(CompraID);


ALTER TABLE Pagamentos
ADD TipoMovimento VARCHAR(10) NOT NULL DEFAULT 'ENTRADA';

-- Listar todos os pagamentos de ENTRADA
SELECT * FROM Pagamentos
WHERE TipoMovimento = 'ENTRADA';

-- Listar todos os pagamentos de SAIDA
SELECT * FROM Pagamentos
WHERE TipoMovimento = 'SAIDA';

ALTER TABLE Pagamentos
ALTER COLUMN TipoMovimento INT NOT NULL DEFAULT 0; -- 0 = ENTRADA, 1 = SAIDA

-- 1️⃣ Atualizar valores existentes
UPDATE Pagamentos
SET TipoMovimento = CASE
    WHEN TipoMovimento = 'ENTRADA' THEN 0
    WHEN TipoMovimento = 'SAIDA' THEN 1
    ELSE 0
END;

-- 2️⃣ Alterar coluna para INT
ALTER TABLE Pagamentos
ALTER COLUMN TipoMovimento INT NOT NULL;

-- 3️⃣ Adicionar default
ALTER TABLE Pagamentos
ADD CONSTRAINT DF_Pagamentos_TipoMovimento
DEFAULT 0 FOR TipoMovimento;



SELECT name AS ConstraintName
FROM sys.foreign_keys
WHERE parent_object_id = OBJECT_ID('Pagamentos')
AND referenced_object_id = OBJECT_ID('Compras');

ALTER TABLE Pagamentos
DROP CONSTRAINT FK_Pagamentos_Compras;

ALTER TABLE Pagamentos
DROP COLUMN CompraID;

UPDATE Pagamentos
SET TipoMovimento =  'ENTRADA'
WHERE TipoMovimento = 'SAIDA';

SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Compras';

UPDATE Compras
SET Total = (
    SELECT SUM(i.Quantidade * i.PrecoUnitario)
    FROM ItensCompra i
    WHERE i.CompraID = Compras.CompraID
);

UPDATE Compras
SET Total = (
    SELECT SUM(i.Quantidade * i.PrecoUnitario)
    FROM ItensCompra i
    WHERE i.CompraID = Compras.CompraID
);

DROP TRIGGER IF EXISTS AtualizaTotalCompra;


SELECT *
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_NAME LIKE '%Estoque%';

SELECT COLUMN_NAME
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'EstoqueMovimentos'; -- use o nome certo da tabela


SELECT * FROM EstoqueMovimentos;

SELECT ..., EstoqueMovimento
FROM Produtos



SELECT *
FROM Produtos p
LEFT JOIN Categorias c ON p.CategoriaID = c.CategoriaID
LEFT JOIN Fornecedores f ON p.FornecedorID = f.FornecedorID
WHERE c.CategoriaID IS NULL
   OR f.FornecedorID IS NULL

    SELECT*
        FROM Produtos;
        SELECT*
        FROM Usuarios;

SELECT DISTINCT FornecedorID
FROM Produtos
WHERE FornecedorID NOT IN (
    SELECT FornecedorID FROM Fornecedores
);


INSERT INTO Fornecedores (FornecedorID, Nome)
VALUES
(1, 'Distribuidora Beliul'),
(2, 'Fornecedor Primix'),
(3, 'Distribuidora FJT'),
(4, 'Distribuidora Luro');

SELECT DISTINCT FornecedorID
FROM Produtos
WHERE FornecedorID NOT IN (
    SELECT FornecedorID FROM Fornecedores
);

SELECT FornecedorID, Nome
FROM Fornecedores
ORDER BY FornecedorID;

INSERT INTO Fornecedores (FornecedorID, Nome)
VALUES
(1, 'Fornecedor Geral'),
(2, 'Fornecedor Alternativo'),
(8, 'Fornecedor Local'),
(10, 'Fornecedor Regional');

UPDATE Produtos
SET FornecedorID = 9
WHERE FornecedorID IN (1, 2, 8, 10);

SELECT DISTINCT FornecedorID
FROM Produtos
WHERE FornecedorID NOT IN (
    SELECT FornecedorID FROM Fornecedores
);

CREATE UNIQUE INDEX IX_Usuarios_Username ON Usuarios (Username);

SELECT UsuarioID, Username, SenhaHash
FROM Usuarios
WHERE SenhaHash IS NULL;

UPDATE Usuarios
SET SenhaHash = '123456'  -- ou qualquer senha temporária
WHERE UsuarioID = 1;    -- substitua pelo ID do admin

ALTER TABLE Usuarios
ALTER COLUMN Username VARCHAR(50) NOT NULL;

ALTER TABLE Usuarios
ALTER COLUMN SenhaHash VARCHAR(255) NOT NULL;

SELECT name 
FROM sys.objects 
WHERE type = 'UQ' AND parent_object_id = OBJECT_ID('Usuarios');

UQ__Usuarios__536C85E461F8D09C

ALTER TABLE Usuarios
DROP CONSTRAINT name;

DROP INDEX IX_Usuarios_Username ON Usuarios;
CREATE UNIQUE INDEX IX_Usuarios_Username
ON Usuarios(Username);

ALTER TABLE Usuarios
ADD CONSTRAINT UQ_Usuarios_Username UNIQUE (Username);

SELECT * FROM Usuarios WHERE Username IS NULL;

SELECT UsuarioID, FuncionarioID, Username, SenhaHash, NivelAcesso
FROM Usuarios
WHERE
    FuncionarioID IS NULL
    OR Username IS NULL
    OR SenhaHash IS NULL
    OR NivelAcesso IS NULL;


 /* ===========================
   LIMPEZA SEGURA
   =========================== */

-- Remover índice se existir
IF EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_Usuarios_Username'
      AND object_id = OBJECT_ID('Usuarios')
)
BEGIN
    DROP INDEX IX_Usuarios_Username ON Usuarios;
END
GO

-- Remover constraint UNIQUE se existir
DECLARE @UQName NVARCHAR(128);

SELECT @UQName = name
FROM sys.objects
WHERE type = 'UQ'
  AND parent_object_id = OBJECT_ID('Usuarios');

IF @UQName IS NOT NULL
BEGIN
    EXEC('ALTER TABLE Usuarios DROP CONSTRAINT ' + @UQName);
END
GO

-- Remover FK se existir
IF EXISTS (
    SELECT 1
    FROM sys.foreign_keys
    WHERE name = 'FK_Usuarios_Funcionarios'
)
BEGIN
    ALTER TABLE Usuarios DROP CONSTRAINT FK_Usuarios_Funcionarios;
END
GO

-- Remover tabela se existir
IF OBJECT_ID('Usuarios', 'U') IS NOT NULL
BEGIN
    DROP TABLE Usuarios;
END
GO

/* ===========================
   CRIAÇÃO CORRETA
   =========================== */

CREATE TABLE Usuarios
(
    UsuarioID INT IDENTITY(1,1) PRIMARY KEY,
    FuncionarioID INT NOT NULL,
    Username VARCHAR(50) NOT NULL,
    SenhaHash VARCHAR(255) NOT NULL,
    NivelAcesso VARCHAR(50) NOT NULL,
    CONSTRAINT UQ_Usuarios_Username UNIQUE (Username),
    CONSTRAINT FK_Usuarios_Funcionarios
        FOREIGN KEY (FuncionarioID)
        REFERENCES Funcionarios(FuncionarioID)
        ON DELETE NO ACTION
        ON UPDATE CASCADE
);
GO

CREATE INDEX IX_Usuarios_Username
ON Usuarios (Username);
GO


INSERT INTO Usuarios (FuncionarioID, Username, SenhaHash, NivelAcesso)
VALUES (1, 'admin', '123456', 'Admin');

SELECT * FROM Usuarios;

SELECT * FROM Funcionarios;


SELECT * FROM Produtos WHERE ProdutoID = 24;

UPDATE EstoqueMovimentos
SET Tipo = 'ENTRADA'
WHERE Tipo = 'ATUALIZAÇÃO';

SELECT * FROM Produtos WHERE ProdutoID = 1;

