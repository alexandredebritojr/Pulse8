-- Script de inicialização do banco de dados Pulse8
-- Este script será executado automaticamente quando o container PostgreSQL for criado

-- Criar extensões necessárias
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
CREATE EXTENSION IF NOT EXISTS "pgcrypto";

-- Configurar timezone
SET timezone = 'America/Sao_Paulo';

-- Criar usuário adicional se necessário (opcional)
-- CREATE USER pulse8_user WITH PASSWORD 'pulse8_password';
-- GRANT ALL PRIVILEGES ON DATABASE Pulse8Db TO pulse8_user;

-- Log de inicialização
DO $$
BEGIN
    RAISE NOTICE 'Banco de dados Pulse8Db inicializado com sucesso!';
    RAISE NOTICE 'Timezone configurado para: %', current_setting('timezone');
    RAISE NOTICE 'Extensões UUID e Crypto carregadas';
END $$;








