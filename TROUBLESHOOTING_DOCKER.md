# 🔧 Solução de Problemas - Docker Connectivity

## ❌ Erro Atual
```
ERROR: Get "https://registry-1.docker.io/v2/": net/http: request canceled while waiting for connection (Client.Timeout exceeded while awaiting headers)
```

## 🎯 Soluções (em ordem de prioridade)

### 1. 🚀 Solução Rápida - Execute como Administrador
```powershell
# Abra PowerShell como Administrador e execute:
cd C:\Users\DELL\src
.\fix-docker-connectivity.ps1
```

### 2. 🌐 Configuração Manual de DNS
```powershell
# Configure DNS público no Windows:
netsh interface ip set dns "Wi-Fi" static 8.8.8.8
netsh interface ip add dns "Wi-Fi" 8.8.4.4 index=2
```

### 3. 🔄 Reiniciar Docker Desktop
```powershell
# Parar Docker Desktop
taskkill /f /im "Docker Desktop.exe"
Start-Sleep -Seconds 10

# Reiniciar Docker Desktop
Start-Process "C:\Program Files\Docker\Docker\Docker Desktop.exe"
```

### 4. 📥 Download Manual de Imagens
```powershell
# Execute este script para baixar imagens manualmente:
.\download-images.ps1
```

### 5. 🏢 Configuração de Proxy (se em rede corporativa)
```powershell
# Configure proxy no Docker Desktop:
# Settings > Resources > Proxies
# Ou configure via daemon.json:
```

Crie o arquivo `%USERPROFILE%\.docker\daemon.json`:
```json
{
  "proxies": {
    "default": {
      "httpProxy": "http://proxy.empresa.com:8080",
      "httpsProxy": "http://proxy.empresa.com:8080",
      "noProxy": "localhost,127.0.0.1"
    }
  }
}
```

### 6. 🛡️ Desativar Antivírus/Firewall Temporariamente
- Desative temporariamente o Windows Defender Firewall
- Desative temporariamente o antivírus
- Teste novamente

### 7. 🔧 Configuração Avançada do Docker
```powershell
# Pare o Docker Desktop
taskkill /f /im "Docker Desktop.exe"

# Configure daemon.json
$daemonConfig = @{
    "registry-mirrors" = @(
        "https://mirror.gcr.io",
        "https://dockerhub.azk8s.cn"
    )
    "dns" = @("8.8.8.8", "1.1.1.1")
    "max-concurrent-downloads" = 1
    "max-concurrent-uploads" = 1
} | ConvertTo-Json -Depth 10

$daemonConfig | Out-File -FilePath "$env:USERPROFILE\.docker\daemon.json" -Encoding UTF8

# Reinicie Docker Desktop
Start-Process "C:\Program Files\Docker\Docker\Docker Desktop.exe"
```

## 🎯 Alternativas se Docker não Funcionar

### Opção 1: PostgreSQL Local
```powershell
# Instalar PostgreSQL diretamente no Windows
# Download: https://www.postgresql.org/download/windows/
# Use a connection string: "Host=localhost;Port=5432;Database=Pulse8Db;Username=postgres;Password=postgres"
```

### Opção 2: Usar Docker Compose Offline
```powershell
# Se você já tem as imagens baixadas:
docker-compose -f docker-compose-offline.yml up -d
```

### Opção 3: Usar Imagens Locais
```powershell
# Verificar imagens disponíveis:
docker images

# Se tiver postgres local:
docker run -d --name pulse8-postgres -e POSTGRES_DB=Pulse8Db -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=postgres -p 5432:5432 postgres:15-alpine
```

## 🧪 Testes de Conectividade

### Teste 1: Ping Docker Hub
```powershell
ping registry-1.docker.io
```

### Teste 2: Teste DNS
```powershell
nslookup registry-1.docker.io
```

### Teste 3: Teste HTTP
```powershell
curl -I https://registry-1.docker.io/v2/
```

## 📞 Suporte Adicional

Se nenhuma solução funcionar:

1. **Verifique sua conexão de internet**
2. **Teste em outra rede (hotspot móvel)**
3. **Verifique se há proxy corporativo**
4. **Contate o administrador de rede**

## 🎉 Após Resolver

Execute:
```powershell
cd C:\Users\DELL\src
docker-compose up -d
```

Verifique se está funcionando:
```powershell
docker-compose ps
```








