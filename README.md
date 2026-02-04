🚀 Cadastro de Usuários – Fullstack

Projeto fullstack de cadastro de usuários, desenvolvido com o objetivo de praticar e consolidar conhecimentos em React e .NET Web API, seguindo uma estrutura profissional utilizada em projetos reais (monorepo).

A aplicação é composta por um frontend responsável pela interface com o usuário e um backend responsável pelas regras de negócio, persistência de dados e exposição de uma API REST.

🧠 Visão Geral

O sistema permite o cadastro e gerenciamento de usuários, com comunicação direta entre frontend e backend via HTTP. O projeto foi estruturado pensando em boas práticas de organização de código, versionamento com Git e fácil escalabilidade para cenários reais, como aplicações SaaS.

🗂️ Estrutura do Projeto
CadastroUsuario/
├── CadastroCliente/        # Frontend (React + Vite)
│   ├── src/
│   ├── public/
│   ├── package.json
│   └── vite.config.js
│
├── CadastroUsuarios.API/   # Backend (.NET 8 Web API)
│   ├── Controllers/
│   ├── Models/
│   ├── DTOs/
│   ├── Data/
│   ├── Program.cs
│   └── appsettings.json
│
└── .gitignore

🖥️ Tecnologias Utilizadas

Frontend: React, Vite, JavaScript, Axios e CSS.
Backend: .NET 8, ASP.NET Web API, Entity Framework Core, SQLite e Swagger.

🔗 Integração Frontend ↔ Backend

A comunicação entre o frontend e o backend é feita por meio de uma API REST. O frontend consome os endpoints expostos pelo backend utilizando Axios, apontando para a URL local da API.

Exemplo de configuração:

import axios from "axios";

export const api = axios.create({
  baseURL: "https://localhost:5001"
});

▶️ Como Rodar o Projeto Localmente

Para rodar o backend, acesse a pasta CadastroUsuarios.API, restaure as dependências e inicie a aplicação:

dotnet restore
dotnet run


A API ficará disponível em https://localhost:5001, com documentação interativa no Swagger em https://localhost:5001/swagger.

Para rodar o frontend, acesse a pasta CadastroCliente, instale as dependências e inicie o servidor de desenvolvimento:

npm install
npm run dev


O frontend ficará disponível em http://localhost:5173.

📌 Funcionalidades

Cadastro de usuários, listagem de usuários, integração completa com API REST, validação de dados no backend e armazenamento seguro de senhas utilizando hash.

🎯 Objetivo do Projeto

Este projeto foi desenvolvido com o objetivo de consolidar conhecimentos em desenvolvimento fullstack, aplicar boas práticas de arquitetura e versionamento, simular um projeto real utilizado em empresas e servir como projeto de portfólio para vagas de estágio e posições júnior.

👨‍💻 Autor

Desenvolvido por Bruno Guedes, estudante e desenvolvedor web com foco em React, .NET e Cloud (AWS).
Implementar autenticação com JWT, controle de permissões (roles), dockerização da aplicação, deploy na AWS e evolução da interface do usuário.

🔥 Projeto em constante evolução, focado em aprendizado e boas práticas de desenvolvimento.
