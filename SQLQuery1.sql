create database Livraria;
use Livraria;
CREATE TABLE tb_produtos(
id_produto Int IDENTITY(1,1) PRIMARY KEY,
descricao varchar(200),
dataLote date,
categoria varchar(200),
quantidade int,
marca varchar(200),
precoCusto decimal(10,2),
precoVenda decimal (10,2),
foto varchar (255));

select * from tb_produtos




