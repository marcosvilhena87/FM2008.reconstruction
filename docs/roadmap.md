# Reconstrução modernizada
- Fase 01: aplicativo Windows, seleção de processo, consulta de jogador por ID, build automatizado.
- Fase 02: carregamento completo, pesquisa por nome e entidades relacionadas.
- Fase 03: abas de informações, atributos, posições, personalidade, contratos e relações.
- Fase 04: clubes, equipes, nações, ligas e funcionários.
- Fase 05: edição seletiva com validação de identidade, conflitos, confirmação e releitura. Depende de API de escrita validada no mapping.
- Fase 06: paridade funcional, testes em jogo real, distribuição.
A interface inicial usa WinForms e .NET 10 x86. A dependência mapping é fixada por commit e compilada sem copiar arquivos para o repositório. Nenhuma gravação em memória nesta fase.
