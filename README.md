# Among Us Host Roles

Protótipo de mod host-only para Among Us Steam (PC), feito com BepInEx 6 IL2CPP e C#.

Apenas o host precisa de instalar o mod. Nos clientes oficiais, as habilidades usam um papel base compatível; o host gere os papéis personalizados e as regras adicionais.

Esta versão alvo é o Among Us Steam `2026.9.29` e inclui **30 papéis**.

Os nomes dos papéis personalizados aparecem abaixo dos nomes dos jogadores para todos. Nos clientes oficiais, as habilidades continuam a ser as do papel base.

## Papéis disponíveis

### Funções base — 13

- Crewmate, Impostor, Scientist, Engineer, Guardian Angel, Shapeshifter, Noisemaker, Phantom, Tracker, Detective, Viper, Judge e Spirit Guide.

### Papéis de abate — 5

- **Sheriff:** 3 disparos; errar num crewmate mata o Xerife.
- **Deputy:** 2 disparos; errar num crewmate mata o Deputy.
- **Vigilante:** 1 disparo e não pode abater crewmates.
- **Marksman:** 5 disparos e só abate impostores.
- **Sharpshooter:** 2 disparos de precisão e só abate impostores.

Estes papéis usam desync de papel: o jogador vê o papel Impostor para ter o botão de abate, enquanto o host e os outros clientes veem uma base de crew. As tentativas de abate são validadas pelo host.

### Peso de voto — 3

- **Mayor:** voto vale 2.
- **Senator:** voto vale 2.
- **President:** voto vale 3.

### Neutral — 2

- **Jester:** regista vitória no host se for expulso.
- **Terrorist:** regista vitória no host se morrer.

### Variantes — 7

- Miner, Camouflage, Escapee, Ninja e Cleaner usam a capacidade base de Shapeshifter.
- Gangster e Serial Killer usam a função base de Impostor.

## Comandos do host

Use o chat do host:

- `/roles` — lista os 30 papéis disponíveis.
- `/setrole <jogador|id> <papel>` — atribui um papel no lobby ou durante a partida.
- `/myrole` — mostra o papel personalizado do host.
- `/help` — mostra os comandos.

Exemplos:

```text
/setrole 2 sheriff
/setrole Ana jester
/setrole 4 president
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

1. Instala o BepInEx 6 IL2CPP no Among Us Steam.
2. Executa o jogo uma vez para gerar `BepInEx/interop`.
3. Copia `src/AmongUsHostRoles/bin/Release/net6.0/AmongUsHostRoles.dll` para `BepInEx/plugins`.
4. Entra numa partida como host e usa `/roles`.

## Limitações

- É um protótipo; precisa de testes numa partida real com clientes oficial e modded.
- Nos clientes sem mod, as habilidades correspondem ao papel base, mas o nome personalizado é visível para todos.
- Jester e Terrorist registam a vitória e enviam uma mensagem no host, mas o ecrã de vitória personalizado ainda não está implementado.
- Algumas funções são variantes das capacidades base e não têm mecânicas adicionais.
- Atualizações do Among Us podem alterar as APIs IL2CPP e exigir atualização das referências.

Este projeto não é afiliado nem endossado pela Innersloth.
