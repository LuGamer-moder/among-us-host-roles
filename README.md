# Among Us Host Roles

Mod host-only para Among Us Steam (PC), feito com BepInEx 6 IL2CPP e C#.

O objetivo é permitir que apenas o host instale o mod e controle papéis personalizadas durante a partida. Os jogadores sem o mod mantêm um papel base compatível com o cliente oficial; o host gere as regras adicionais.

## Estado

- Estrutura inicial do plugin BepInEx.
- Catálogo das funções base disponíveis na versão Steam 2026.9.29.
- Verificação de host para os próximos comandos e patches.

## Build

Requisito: .NET SDK 6 ou superior.

```bash
dotnet restore src/AmongUsHostRoles/AmongUsHostRoles.csproj
dotnet build src/AmongUsHostRoles/AmongUsHostRoles.csproj -c Release
```

O feed BepInEx está configurado em `NuGet.Config`.

## Installation

1. Instala o BepInEx 6 IL2CPP no Among Us Steam.
2. Executa o jogo uma vez para gerar `BepInEx/interop`.
3. Copia `AmongUsHostRoles.dll` para `BepInEx/plugins`.
4. Entra numa partida como host.

## Limitações

Papéis personalizados não aparecem como tais nos clientes sem mod. Eles usam um papel base do jogo oficial e as regras adicionais são processadas pelo host. A compatibilidade exata depende da versão do Among Us e dos assemblies IL2CPP.

Este projeto não é afiliado nem endossado pela Innersloth.
