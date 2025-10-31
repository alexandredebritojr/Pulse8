# Scripts para Criação de Categorias de Despesas

Este diretório contém scripts para criar a tabela de categorias de despesas e inserir dados padrão no banco PostgreSQL.

## Arquivos Disponíveis

### 1. `CreateExpenseCategoriesPostgreSQL.sql`
Script completo com verificações e tratamento de erros.

### 2. `CreateExpenseCategoriesSimplePostgreSQL.sql` ⭐ **RECOMENDADO**
Script simples e direto para execução rápida.

### 3. `ExecuteExpenseCategoriesScript.ps1`
Script PowerShell para automatizar a execução.

## Como Executar

### Opção 1: Execução Manual (Recomendada)

1. **Abra o pgAdmin ou psql**
2. **Conecte-se ao seu banco de dados**
3. **Execute o script:**
   ```sql
   -- Copie e cole o conteúdo de CreateExpenseCategoriesSimplePostgreSQL.sql
   ```

### Opção 2: Via PowerShell

```powershell
# Execute o script PowerShell
.\ExecuteExpenseCategoriesScript.ps1 -ConnectionString "host=localhost port=5432 dbname=pulse8 user=seu_usuario password=sua_senha"
```

### Opção 3: Via psql (Linha de Comando)

```bash
psql -h localhost -p 5432 -U seu_usuario -d pulse8 -f CreateExpenseCategoriesSimplePostgreSQL.sql
```

## O que o Script Faz

### 1. **Cria a Tabela `ExpenseCategories`**
- Campos: Id, Name, Description, Color, IsActive, OrganizationId, etc.
- Índices para performance
- Constraints de validação

### 2. **Cria Organização Padrão** (se não existir)
- Nome: "Organização Padrão"
- CNPJ: 00.000.000/0001-00
- Configurações padrão para Brasil

### 3. **Insere Categorias Padrão**
- **Local** - Aluguel de espaços (#3B82F6)
- **Equipamentos** - Som, iluminação (#10B981)
- **Marketing** - Publicidade (#F59E0B)
- **Segurança** - Segurança e vigilância (#EF4444)
- **Alimentação** - Comida e bebidas (#8B5CF6)
- **Decoração** - Decoração (#EC4899)
- **Transporte** - Transporte (#06B6D4)
- **Hospedagem** - Hospedagem (#84CC16)
- **Outros** - Outras despesas (#6B7280)

## Verificação

Após executar o script, você pode verificar se tudo foi criado corretamente:

```sql
-- Verificar se a tabela foi criada
SELECT table_name FROM information_schema.tables WHERE table_name = 'ExpenseCategories';

-- Verificar as categorias inseridas
SELECT "Name", "Description", "Color", "IsActive" 
FROM "ExpenseCategories" 
WHERE "IsDeleted" = false 
ORDER BY "Name";
```

## Estrutura da Tabela

```sql
CREATE TABLE "ExpenseCategories" (
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "Name" VARCHAR(100) NOT NULL,
    "Description" VARCHAR(500),
    "Color" VARCHAR(7) DEFAULT '#000000',
    "IsActive" BOOLEAN DEFAULT true,
    "OrganizationId" UUID NOT NULL,
    "CreatedAt" TIMESTAMP WITH TIME ZONE DEFAULT NOW(),
    "UpdatedAt" TIMESTAMP WITH TIME ZONE,
    "CreatedBy" VARCHAR(100),
    "UpdatedBy" VARCHAR(100),
    "IsDeleted" BOOLEAN DEFAULT false,
    "DeletedAt" TIMESTAMP WITH TIME ZONE,
    "DeletedBy" VARCHAR(100)
);
```

## Troubleshooting

### Erro: "relation 'Organizations' does not exist"
- Execute primeiro o script de criação das tabelas principais
- Ou comente a linha de foreign key no script

### Erro: "permission denied"
- Verifique se o usuário tem permissões de CREATE TABLE
- Execute como superuser se necessário

### Erro: "duplicate key value"
- As categorias já existem no banco
- O script é idempotente, pode ser executado novamente

## Próximos Passos

1. **Teste a API**: Verifique se os endpoints de categorias estão funcionando
2. **Crie mais categorias**: Use a API para adicionar categorias específicas
3. **Configure permissões**: Ajuste as permissões de usuários conforme necessário

## Suporte

Em caso de problemas:
1. Verifique os logs do PostgreSQL
2. Confirme se todas as dependências estão criadas
3. Teste a conexão com o banco de dados
