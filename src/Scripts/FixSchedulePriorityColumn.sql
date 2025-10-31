-- Script para corrigir o tipo da coluna Priority na tabela Schedules
-- Execute este script no banco de dados PostgreSQL

-- Verificar se a coluna Priority existe e qual é o tipo atual
-- SELECT column_name, data_type FROM information_schema.columns 
-- WHERE table_name = 'Schedules' AND column_name = 'Priority';

-- Se a coluna Priority for do tipo text, vamos convertê-la para integer
-- Primeiro, vamos fazer backup dos dados existentes
-- CREATE TABLE "Schedules_backup" AS SELECT * FROM "Schedules";

-- Converter a coluna Priority de text para integer
-- Se houver valores não numéricos, eles serão convertidos para 0
ALTER TABLE "Schedules" 
ALTER COLUMN "Priority" TYPE integer USING 
  CASE 
    WHEN "Priority" ~ '^[0-9]+$' THEN "Priority"::integer
    ELSE 0
  END;

-- Definir valor padrão
ALTER TABLE "Schedules" 
ALTER COLUMN "Priority" SET DEFAULT 0;

-- Verificar se a conversão foi bem-sucedida
-- SELECT column_name, data_type FROM information_schema.columns 
-- WHERE table_name = 'Schedules' AND column_name = 'Priority';
