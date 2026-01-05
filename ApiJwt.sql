CREATE DATABASE dbapijwt

use dbapijwt

create table Usuario(
	IdUsuario int primary key identity(1,1),
	NombreUsuario varchar(30),
	Clave varchar(20)
)
insert into Usuario(NombreUsuario,Clave) 
values 
('Adrian','Adrian123')

select * from Usuario;

create table HistorialRefreshToken(

	IdHistorialToken int primary key identity(1,1),
	IdUsuario int references Usuario(IdUsuario),
	Token varchar(500),
	RefreshToken varchar(200),
	FechaCreacion datetime,
	FechaExpiracion datetime,
	EsActivo AS (iif(FechaExpiracion < getdate(), convert(bit,0),convert(bit,1)))

)