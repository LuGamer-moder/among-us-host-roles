# Among Us Improver — Studio app

App de chat em dry-run para pedir melhorias específicas ao mod Among Us Host Roles.

## Run local

Requisitos: Mistral CLI, uv, Docker, Bun e Git.

1. Define `MISTRAL_API_KEY` no `.env` com uma key válida.
2. Instala as dependências:
   ```bash
   bun run install-all
   ```
3. Arranca:
   ```bash
   mistral dev --no-open
   ```

A gateway local fica em `http://studio.apps.localhost:8080`.

## API

```text
POST /api/improvements
Content-Type: application/json

{"message":"Melhora o Doctor"}
```

A resposta indica `completed`, `failed`, `running` ou `blocked`, com o texto do agente e os ids da sessão/turno.

## Checks

```bash
bun run check
uv run --all-packages pytest apps/api/tests/test_improvements.py -q
```

## Limitações

- Esta versão é dry-run: não faz push nem merge no GitHub.
- O worker sempre ativo e o merge direto requerem pay-as-you-go/Enterprise, Mistral GitHub App e credential partilhado.
- Docker parado impede o Postgres local; a app pode arrancar sem base de dados.
