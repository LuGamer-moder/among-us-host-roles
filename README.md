# Among Us Host Roles

Protótipo de mod host-only para Among Us Steam (PC), feito com BepInEx 6 IL2CPP e C#.

Apenas o host precisa de instalar o mod. Os jogadores que não têm o mod/verão um papel base compatível com o cliente oficial; o host gere os papéis personalizados e as regras adicionais.

## Papéis disponíveis

| Papel | Papel base | Função |
| --- | --- | --- |
| Sheriff | Impostor | Tem 3 disparos; errar num crewmate mata o Xerife. |
| Jester | Crewmate | Regista vitória no host se for expulso. |
| Mayor | Crewmate | O voto conta como dois no cálculo do host. |
| Engineer | Engineer | Repara dispositivos. |
| Guardian | Guardian Angel | Protege um jogador. |
| Detective | Detective | Investiga jogadores e locais. |
| Tracker | Tracker | Rastreia jogadores. |
| Phantom | Phantom | Fica invisível. |
| Viper | Viper | Envenena alvos. |
| Scientist | Scientist | Usa o sensor de vida. |
| Shapeshifter | Shapeshifter | Muda de aparência. |
| Noisemaker | Noisemaker | Cria ruído. |

O Xerife usa desync de papel: o jogador vê o papel Impostor para ter o botão de abate, enquanto o host e os outros clientes veem uma base de crew. As tentativas de abate são validadas pelo host.

## Comandos do host

Use o chat do host:

- `/roles` — lista os papéis disponíveis.
- `/setrole <jogador|id> <papel>` — atribui um papel no lobby ou durante a partida.
- `/myrole` — mostra o papel personalizado do host.
- `/help` — mostra os comandos.

Exemplo:

```text
/setrole 2 sheriff
/setrole Ana jester
```

## Build

Requisitos: .NET SDK 6 ou superior.

```bash
dotnet restore src/AmongUsHostRoles/AmongUsHostRoles.csproj
dotnet build src/AmongUsHostRoles/AmongUsHostRoles.csproj -c Release
dotnet test tests/AmongUsHostRoles.Tests/AmongUsHostRoles.Tests.csproj -c Release
```

O feed BepInEx está configurado em `NuGet.Config`. A versão alvo é Among Us Steam 2025.9.9 com BepInEx `6.0.0-be.692`.

## Instalação

1. Instala o BepInEx 6 IL2CPP no Among Us Steam.
2. Executa o jogo uma vez para gerar `BepInEx/interop`.
3. Copia `src/AmongUsHostRoles/bin/Release/net6.0/AmongUsHostRoles.dll` para `BepInEx/plugins`.
4. Entra numa partida como host e usa `/roles`.

## Limitações

- É um protótipo; precisa de testes numa partida real com clientes oficial e modded.
- Clientes sem mod veem o papel base, não o nome do papel personalizado.
- O Jester regista a vitória e envia uma mensagem no host, mas o ecrã de vitória personalizado ainda não está implementado.
- Atualizações do Among Us podem alterar as APIs IL2CPP e exigir atualização das referências.

Este projeto não é afiliado nem endossado pela Innersloth.
