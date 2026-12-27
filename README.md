<div align="center">

# ⚛️ Quantum

**Plataforma de gestão contábil para escritórios de contabilidade**

Domínio contábil, cadastro de clientes e usuários, e controle de acesso por perfis.

![CI](https://github.com/wendersonqsantos/Quantum/actions/workflows/ci.yml/badge.svg)
![Status](https://img.shields.io/badge/status-em_desenvolvimento-F59E0B?style=for-the-badge)
![.NET](https://img.shields.io/badge/.NET_10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)

</div>

---

## 💡 Sobre

O Quantum nasceu de mais de 10 anos de vivência contábil e administrativa (2011 a 2025): organizar a rotina de um escritório contábil em um sistema com regras de negócio claras. O desenvolvimento é incremental, e o foco atual está no domínio, na administração e no controle de acesso.

## ✨ Funcionalidades

| Funcionalidade | Status |
| --- | :---: |
| Entidades e regras de escritórios, usuários e clientes | ✅ |
| Validação de CPF, CNPJ e dados cadastrais | ✅ |
| Perfis de acesso e associação entre usuários e perfis | 🚧 |
| Configuração inicial de ASP.NET Core, Swagger e OpenAPI | ✅ |
| Persistência com Entity Framework Core e SQL Server | 🚧 |
| Endpoints da API | ⏳ |
| Autenticação e autorização | ⏳ |

✅ pronto · 🚧 em andamento · ⏳ planejado

O projeto tem **35 testes automatizados com xUnit**, cobrindo validações de CPF/CNPJ e regras de cliente, usuário e escritório contábil. O **CI no GitHub Actions** roda restore, build e `dotnet test` a cada push e pull request.

## 🧰 Stack

| Camada | Tecnologia |
| --- | --- |
| API | ASP.NET Core Web API (.NET 10) |
| Dados | Entity Framework Core + SQL Server |
| Documentação | Swagger / OpenAPI |
| Testes | xUnit (35 testes automatizados) |
| CI | GitHub Actions (`dotnet test` em push e pull request) |

## 🗺️ Roadmap

- [x] Estrutura da solution e configuração inicial da API
- [x] Domínio inicial: entidades e regras de escritórios, usuários e clientes
- [x] Validações de CPF e CNPJ, cobertas por testes
- [ ] Perfis de acesso
- [ ] Persistência completa com EF Core
- [ ] Endpoints da API
- [ ] Autenticação e autorização

## 🚀 Como rodar

Pré-requisito: .NET SDK. Por enquanto a API roda **sem banco de dados**: a persistência com EF Core e SQL Server ainda está em andamento (o `DbContext` existe, mas ainda não está registrado, e não há migrations).

```bash
git clone https://github.com/wendersonqsantos/Quantum.git
cd Quantum
dotnet test
```

Para executar a API, rode `dotnet run --project <caminho-do-projeto-api>`. A documentação interativa abre em `/swagger`, ainda **sem endpoints**, porque os controllers fazem parte da próxima etapa.

## 👤 Autor

**Wenderson Santos** · [GitHub](https://github.com/wendersonqsantos)
