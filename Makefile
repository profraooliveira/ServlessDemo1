.PHONY: help setup build run dev stop clean test db-reset

help:
	@echo "📚 Comandos disponíveis:"
	@echo "  make setup    - Configura o ambiente inicial"
	@echo "  make build    - Compila o projeto"
	@echo "  make run      - Roda a aplicação (produção)"
	@echo "  make dev      - Roda em modo desenvolvimento"
	@echo "  make test     - Executa testes da API"
	@echo "  make db-reset - Recria o banco de dados"
	@echo "  make clean    - Limpa arquivos temporários"

setup:
	@echo "🔧 Configurando ambiente..."
	@npm install
	@cd src/StudentApi && dotnet restore
	@mkdir -p data
	@echo "✅ Ambiente configurado!"

build:
	@echo "🏗️ Compilando projeto..."
	@cd src/StudentApi && dotnet build
	@echo "✅ Build concluído!"

run: build
	@echo "🚀 Iniciando aplicação..."
	@serverless offline start --host 0.0.0.0

dev:
	@echo "🔄 Modo desenvolvimento..."
	@cd src/StudentApi && dotnet watch run --urls "http://0.0.0.0:3000"

test:
	@echo "🧪 Testando API..."
	@echo "\n📋 Health Check:"
	@curl -s http://localhost:3000/ | jq
	
	@echo "\n👥 Listando estudantes:"
	@curl -s http://localhost:3000/api/students | jq
	
	@echo "\n➕ Criando novo estudante:"
	@curl -s -X POST http://localhost:3000/api/students \
		-H "Content-Type: application/json" \
		-d '{"name":"Ana Paula","email":"ana@test.com","course":"Engenharia","age":20}' | jq
	
	@echo "\n📊 Estatísticas:"
	@curl -s http://localhost:3000/api/students/stats | jq

db-reset:
	@echo "🗑️ Resetando banco de dados..."
	@rm -f data/students.db
	@cd src/StudentApi && dotnet ef database update
	@echo "✅ Banco recriado!"

clean:
	@echo "🧹 Limpando arquivos temporários..."
	@rm -rf src/StudentApi/bin src/StudentApi/obj
	@rm -rf node_modules
	@rm -f data/students.db
	@echo "✅ Limpeza concluída!"

# Comandos úteis para desenvolvimento
watch-logs:
	@tail -f data/app.log 2>/dev/null || echo "Sem logs disponíveis"

format:
	@cd src/StudentApi && dotnet format

restore:
	@cd src/StudentApi && dotnet restore
	@npm install