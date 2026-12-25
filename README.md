# Football Manager - Real Time Editor 2008

Reconstrução modernizada em C# / WinForms, .NET 10, Windows x86.
Referências: [FMRTE2008](https://github.com/marcosvilhena87/FMRTE2008) e [FM2008.mapping](https://github.com/marcosvilhena87/FM2008.mapping).
Builds previstos: 44497, 48774, 52395, 52512. Validação em jogo real pendente.

## Primeira etapa
Seleção de processo reconhecido, carregamento da lista de jogadores, consulta por ID e visualização de nome, CA, PA e nascimento. Somente leitura. Não há edição ou paridade completa.

## Compilar no Windows
Requer Git e SDK .NET 10.
```powershell
./scripts/bootstrap.ps1
dotnet build src/Editor/Editor.csproj
dotnet run --project src/Editor/Editor.csproj
```
Para executar binários publicados, instalar o .NET Desktop Runtime 10 x86.
O mapping é obtido em revisão fixa. Consulte [roadmap](docs/roadmap.md).
