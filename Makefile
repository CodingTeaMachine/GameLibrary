# Makefile
CONTEXT=GameLibraryDbContext
PROJECT=API

migrate-add:
	dotnet ef migrations add $(name) --context $(CONTEXT) --project $(PROJECT) --startup-project $(PROJECT)

migrate-update:
	dotnet ef database update --context $(CONTEXT) --project $(PROJECT) --startup-project $(PROJECT)