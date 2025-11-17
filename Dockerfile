FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine

# Instalar Node.js e npm
RUN apk add --no-cache nodejs npm make curl bash

# Instalar Serverless Framework
RUN npm install -g serverless@3.38.0 serverless-offline@13.3.0

# Instalar ferramentas do .NET para Lambda
RUN dotnet tool install -g Amazon.Lambda.Tools
ENV PATH="$PATH:/root/.dotnet/tools"

# Criar diretório de trabalho
WORKDIR /workspace

# Copiar arquivos do projeto
COPY package.json .
RUN npm install

COPY . .

# Restaurar pacotes do .NET
WORKDIR /workspace/src/StudentApi
RUN dotnet restore

WORKDIR /workspace

# Expor porta
EXPOSE 3000

# Comando padrão
CMD ["serverless", "offline", "start", "--host", "0.0.0.0"]