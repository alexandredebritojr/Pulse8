# Configuração do PostgreSQL com Docker para Pulse8

Este documento contém as instruções para configurar e executar o PostgreSQL usando Docker Desktop para o projeto Pulse8.

## Pré-requisitos

- Docker Desktop instalado e em execução
- Docker Compose (incluído no Docker Desktop)

## Estrutura de Arquivos

```
src/
├── docker-compose.yml          # Configuração dos containers
├── init-scripts/              # Scripts de inicialização do banco
│   └── 01-init-database.sql   # Script de configuração inicial
└── DOCKER_SETUP.md            # Este arquivo
```

## Como Usar

### 1. Iniciar os Containers

No terminal, navegue até a pasta `src/` e execute:

```bash
cd C:\Users\DELL\src
docker-compose up -d
```

### 2. Verificar Status dos Containers

```bash
docker-compose ps
```

### 3. Parar os Containers

```bash
docker-compose down
```

### 4. Parar e Remover Volumes (CUIDADO: Remove todos os dados)

```bash
docker-compose down -v
```

## Serviços Disponíveis

### PostgreSQL
- **Host:** localhost
- **Porta:** 5432
- **Database:** Pulse8Db
- **Usuário:** postgres
- **Senha:** postgres

### pgAdmin (Interface Web)
- **URL:** http://localhost:8080
- **Email:** admin@pulse8.com
- **Senha:** admin123

## Configuração da Aplicação

A connection string já está configurada no `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=Pulse8Db;Username=postgres;Password=postgres;Pooling=true;"
  }
}
```

## Comandos Úteis

### Conectar ao PostgreSQL via linha de comando
```bash
docker exec -it pulse8-postgres psql -U postgres -d Pulse8Db
```

### Ver logs do PostgreSQL
```bash
docker-compose logs postgres
```

### Ver logs do pgAdmin
```bash
docker-compose logs pgadmin
```

### Backup do banco de dados
```bash
docker exec pulse8-postgres pg_dump -U postgres Pulse8Db > backup.sql
```

### Restaurar backup
```bash
docker exec -i pulse8-postgres psql -U postgres -d Pulse8Db < backup.sql
```

## Troubleshooting

### Container não inicia
1. Verifique se a porta 5432 não está sendo usada por outro serviço
2. Execute `docker-compose logs postgres` para ver os erros

### Problemas de conexão
1. Verifique se o Docker Desktop está rodando
2. Confirme se os containers estão up: `docker-compose ps`
3. Teste a conexão: `docker exec -it pulse8-postgres pg_isready -U postgres`

### Reset completo
```bash
docker-compose down -v
docker system prune -f
docker-compose up -d
```

## Desenvolvimento

Para desenvolvimento, você pode:

1. Usar o pgAdmin para gerenciar o banco visualmente
2. Conectar diretamente via string de conexão na aplicação
3. Executar migrations do Entity Framework normalmente

## Notas Importantes

- Os dados são persistidos em volumes Docker
- O script `01-init-database.sql` é executado automaticamente na primeira inicialização
- As extensões UUID e Crypto são carregadas automaticamente
- O timezone está configurado para America/Sao_Paulo








