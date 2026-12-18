# Quantum

**Plataforma de gestão contábil para escritórios de contabilidade.**

O **Quantum** é um projeto de desenvolvimento de software que busca centralizar e organizar processos administrativos e operacionais de escritórios contábeis em uma única plataforma.

A solução está sendo construída com **C# e .NET**, começando pela modelagem do domínio, pelas regras de negócio e pelas validações. O desenvolvimento é incremental: os módulos são estruturados e testados antes da implementação das funcionalidades completas de API e persistência.

---

## Objetivos

- Centralizar o cadastro e a gestão de escritórios contábeis.
- Organizar clientes, empresas e seus dados cadastrais.
- Estruturar usuários, perfis e permissões de acesso.
- Preparar a plataforma para apoiar rotinas contábeis, fiscais, trabalhistas e financeiras.
- Evoluir com separação de responsabilidades, regras de negócio explícitas e testes automatizados.

## Escopo funcional

Os módulos abaixo representam o escopo planejado do produto. Nem todos estão implementados ainda.

| Módulo | Escopo |
|---|---|
| Administração | Escritórios contábeis, usuários e controle de acesso |
| Clientes e Empresas | Cadastro e relacionamento com os escritórios |
| Documentos | Organização e gestão documental |
| Contábil | Apoio aos processos e rotinas contábeis |
| Fiscal | Rotinas e obrigações fiscais |
| Departamento Pessoal | Processos e rotinas trabalhistas |
| Tarefas e Obrigações | Atividades, responsáveis e prazos |
| Financeiro e Contratos | Gestão financeira e contratual |
| Relatórios | Indicadores e informações gerenciais |

## Estado atual do desenvolvimento

### Implementado no domínio

- **Escritório contábil:** dados cadastrais, validação de CNPJ, estados de situação e operações de ativação, suspensão, reativação e encerramento.
- **Usuário:** vínculo com escritório, validações de nome, e-mail e telefone, controle de situação, ativação, bloqueio, desbloqueio, inativação e registro do último acesso.
- **Cliente:** estrutura de cadastro vinculada a um escritório, identificação de pessoa física ou jurídica por CPF/CNPJ, dados de contato e endereço, além de ativação e inativação.
- **Validação de documentos:** validações centralizadas para CPF e CNPJ.
- **Perfil de acesso:** estrutura de cadastro, atualização e ativação/inativação, com vínculo ao escritório contábil.
- **Associação usuário-perfil:** regras para permitir associação somente entre usuário ativo e perfil ativo do mesmo escritório.

### Infraestrutura e API

- Solução organizada em `Quantum.API` e `Quantum.Tests`.
- Configuração inicial do ASP.NET Core Web API.
- Swagger e OpenAPI configurados para o ambiente de desenvolvimento.
- Entity Framework Core e provedor do SQL Server incluídos no projeto.
- `QuantumDbContext` criado com conjuntos para usuários, perfis, permissões e associações usuário-perfil.
- Chave primária composta configurada para a associação `UsuarioPerfil`.

### Testes

- Projeto de testes automatizados com xUnit.
- **35 testes aprovados** na última execução registrada, cobrindo regras de domínio de escritórios, usuários, clientes e validação de documentos.

> O projeto ainda está em fase de construção. A API está configurada, mas ainda não possui controllers/endpoints publicados. A persistência de clientes também não está concluída; o repositório de clientes contém operações pendentes de implementação. As classes de permissão e associação perfil-permissão ainda são estruturas iniciais.

## Tecnologias

| Tecnologia | Utilização |
|---|---|
| C# | Linguagem principal |
| .NET 10 | Plataforma de desenvolvimento |
| ASP.NET Core Web API | Base da API |
| Entity Framework Core 10 | Mapeamento objeto-relacional |
| SQL Server Provider | Provedor de banco de dados previsto |
| Swagger / OpenAPI | Documentação e exploração da API |
| xUnit | Testes automatizados |
| Git e GitHub | Versionamento e hospedagem do código |
| Visual Studio | Ambiente de desenvolvimento |

## Organização da solução

```text
Quantum/
├── Quantum.API/
│   ├── Data/
│   ├── Domain/
│   │   ├── Administracao/
│   │   └── Shared/
│   ├── Infrastructure/
│   │   └── Persistence/
│   ├── Models/
│   ├── Repositories/
│   ├── Services/
│   ├── Program.cs
│   └── Quantum.API.csproj
├── Quantum.Tests/
│   ├── Domain/
│   │   ├── Administracao/
│   │   ├── Clientes/
│   │   └── Shared/
│   └── Quantum.Tests.csproj
└── Quantum.slnx
```

A estrutura será ampliada conforme os módulos e as camadas da aplicação evoluírem.

## Próximas etapas

1. Consolidar e testar as regras de perfis de acesso.
2. Implementar permissões e o relacionamento entre perfis e permissões.
3. Finalizar o mapeamento e a configuração da persistência com Entity Framework Core e SQL Server.
4. Implementar os repositórios e serviços com persistência real.
5. Criar controllers e endpoints para expor os casos de uso pela API.
6. Evoluir o módulo de clientes e avançar para os demais módulos do sistema.

## Objetivo de longo prazo

Construir uma plataforma contábil integrada, segura e evolutiva, capaz de apoiar a operação de escritórios de contabilidade em suas diferentes áreas.

---

**Quantum — Tecnologia a serviço da contabilidade.**
