# Among Us Host Roles

Protótipo de mod host-only para Among Us Steam (PC), feito com BepInEx 6 IL2CPP e C#.

Para usar os botões custom, todos os jogadores precisam do mod. Sem mod, o jogador recebe apenas a habilidade base; o host continua a gerir as regras.

Esta versão alvo é o Among Us Steam `2026.9.29` e inclui **8 papéis novos e únicos**.

Cada jogador recebe o próprio papel e vê o nome personalizado e a habilidade base correspondente no próprio cliente. O botão de habilidade mostra o nome do papel e usa a habilidade base atribuído. Somente o jogador e o host veem o nome personalizado; os demais veem apenas quando o Snitch revela impostores.

## Papéis disponíveis

- **Snitch:** ao completar todas as tarefas, revela impostores para todos.
- **Doctor:** usa `/protect <doctor> <jogador>` para proteger de um abate; tem 3 usos.
- **Guardian:** usa `/guard <guardian> <jogador>` para proteger até ao fim da ronda; tem 1 uso.
- **Detective:** usa `/investigate <detective> <jogador>` para revelar se é impostor ao host; tem 3 usos.
- **Witness:** o host vê quem abateu cada jogador.
- **Executioner:** usa `/settarget <executioner> <alvo>`; ganha se o alvo for expulso.
- **Arsonist:** ganha se for o último jogador vivo.
- **Witch:** tem 2 disparos e pode abater crewmates sem morrer; usa desync de papel.

## Comandos do host

Use o chat do host:

- `/roles` — lista os 8 papéis.
- `/setrole <jogador|id> <papel>` — atribui um papel no lobby ou durante a partida.
- `/protect <doctor> <jogador>` — Doctor protege de um abate.
- `/guard <guardian> <jogador>` — Guardian protege até ao fim da ronda.
- `/investigate <detective> <jogador>` — Detective revela a equipa do jogador ao host.
- `/settarget <executioner> <alvo>` — define o alvo do Executioner.
- `/myrole` — mostra o papel personalizado do host.
- `/help` — mostra os comandos.

Exemplos:

```text
/setrole 2 snitch
/setrole Ana doctor
/protect Ana 2
/setrole 4 executioner
/settarget 4 2
```

## Build

Requisitos: .NET SDK 6 ou superior.

```bash
dotnet restore src/AmongUsHostRoles/AmongUsHostRoles.csproj
dotnet build src/AmongUsHostRoles/AmongUsHostRoles.csproj -c Release
dotnet test tests/AmongUsHostRoles.Tests/AmongUsHostRoles.Tests.csproj -c Release
```

O feed BepInEx está configurado em `NuGet.Config`. A versão alvo é Among Us Steam `2026.9.29` com BepInEx `6.0.0-be.735`.

## Instalação

1. Instala o BepInEx 6 IL2CPP e o mod em todos os jogadores para usar os botões custom.
2. Executa o jogo uma vez para gerar `BepInEx/interop`.
3. Copia `src/AmongUsHostRoles/bin/Release/net6.0/AmongUsHostRoles.dll` para `BepInEx/plugins`.
4. Entra numa partida como host e usa `/roles`.

## Limitações

- É um protótipo; precisa de testes numa partida real com clientes oficial e modded.
- Nos clientes sem mod, cada jogador recebe a habilidade base do próprio papel; as mecânicas personalizadas continuam a ser geridas pelo host.
- Clientes sem mod não recebem botões custom; vêem apenas a habilidade base.
- Executioner e Arsonist registam a vitória e enviam uma mensagem no host, mas o ecrã de vitória personalizado ainda não está implementado.
- Atualizações do Among Us podem alterar as APIs IL2CPP e exigir atualização das referências.

Este projeto não é afiliado nem endossado pela Innersloth.
