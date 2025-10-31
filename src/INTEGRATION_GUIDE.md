# 🔗 Guia de Integração - Login Frontend ↔ API

## ✅ **IMPLEMENTAÇÃO CONCLUÍDA**

### **Backend (API) - C# .NET 8**
- ✅ JWT Authentication configurado
- ✅ AuthController com endpoints:
  - `POST /api/auth/login`
  - `POST /api/auth/register` 
  - `GET /api/auth/me`
  - `POST /api/auth/refresh`
- ✅ AuthService com lógica de autenticação
- ✅ DTOs e Models definidos

### **Frontend (Next.js) - TypeScript**
- ✅ AuthService integrado com API real
- ✅ AuthContext atualizado
- ✅ Tela de login integrada
- ✅ Cliente API com interceptors
- ✅ Gerenciamento de token JWT

---

## 🚀 **COMO TESTAR A INTEGRAÇÃO**

### **1. Iniciar a API**
```bash
cd C:\Users\DELL\src\Pulse8.API
dotnet run
```
**URL:** `http://localhost:5000`

### **2. Iniciar o Frontend**
```bash
cd C:\Users\DELL\pulse8-frontend
npm run dev
```
**URL:** `http://localhost:3000`

### **3. Testar Login**
1. Acesse: `http://localhost:3000/login`
2. Use as credenciais:
   - **Email:** `admin@pulse8.com`
   - **Senha:** `admin123`
3. Deve redirecionar para `/dashboard`

---

## 🔧 **CONFIGURAÇÕES IMPORTANTES**

### **API (appsettings.json)**
```json
{
  "Jwt": {
    "Key": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "Pulse8",
    "Audience": "Pulse8Users",
    "ExpiryMinutes": 60
  }
}
```

### **Frontend (config.ts)**
```typescript
export const config = {
  apiUrl: 'http://localhost:5000/api',
  environment: 'development'
}
```

---

## 📋 **ENDPOINTS DISPONÍVEIS**

### **POST /api/auth/login**
```json
{
  "email": "admin@pulse8.com",
  "password": "admin123"
}
```

**Resposta:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresAt": "2024-01-01T12:00:00Z",
  "user": {
    "id": "guid",
    "firstName": "Admin",
    "lastName": "Sistema",
    "email": "admin@pulse8.com",
    "role": "admin",
    "status": "active",
    "permissions": ["all"]
  }
}
```

### **GET /api/auth/me**
**Headers:** `Authorization: Bearer {token}`

**Resposta:** Dados do usuário autenticado

### **POST /api/auth/register**
```json
{
  "firstName": "João",
  "lastName": "Silva",
  "email": "joao@email.com",
  "password": "senha123",
  "organizationName": "Empresa ABC",
  "cnpj": "12345678000199"
}
```

---

## 🐛 **TROUBLESHOOTING**

### **Erro de CORS**
- Verificar se CORS está configurado na API
- Verificar se a URL da API está correta

### **Erro 401 Unauthorized**
- Verificar se o token está sendo enviado
- Verificar se o token não expirou
- Verificar configuração JWT

### **Erro de Conexão**
- Verificar se a API está rodando na porta 5000
- Verificar se não há firewall bloqueando
- Verificar logs da API

### **Token Inválido**
- Verificar se o token está sendo salvo no localStorage
- Verificar se o token não está corrompido
- Tentar fazer logout e login novamente

---

## 📊 **FLUXO DE AUTENTICAÇÃO**

```mermaid
sequenceDiagram
    participant F as Frontend
    participant A as API
    participant D as Database

    F->>A: POST /api/auth/login
    A->>D: Validar credenciais
    D-->>A: Dados do usuário
    A->>A: Gerar JWT token
    A-->>F: Token + User data
    F->>F: Salvar token no localStorage
    
    Note over F: Próximas requisições
    F->>A: GET /api/auth/me
    A->>A: Validar JWT token
    A-->>F: Dados do usuário
```

---

## 🎯 **PRÓXIMOS PASSOS**

1. **Implementar validação real no banco de dados**
2. **Adicionar refresh token automático**
3. **Implementar logout na API**
4. **Adicionar middleware de autorização**
5. **Implementar roles e permissões**

---

## 📝 **NOTAS IMPORTANTES**

- **Desenvolvimento:** Usando dados mock para teste
- **Produção:** Implementar validação real com banco
- **Segurança:** JWT com chave secreta forte
- **Performance:** Token com expiração de 60 minutos
- **UX:** Interceptors automáticos para token








