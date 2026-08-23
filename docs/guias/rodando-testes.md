# Guia: Rodando Testes

## Pelo editor (dia a dia)

`Window > General > Test Runner`. Abas **EditMode** (regras de simulação — rápidos) e **PlayMode** (integração — entram em play mode). Rode EditMode a cada ciclo TDD; a suíte toda antes de commitar.

## Por CLI (IA, automação, verificação final)

```powershell
powershell -ExecutionPolicy Bypass -File scripts/run-tests.ps1                      # tudo
powershell -ExecutionPolicy Bypass -File scripts/run-tests.ps1 -Platform EditMode   # só EditMode
powershell -ExecutionPolicy Bypass -File scripts/run-tests.ps1 -Filter HealthTests  # filtro por nome
```

O script roda o Unity em batchmode, espera, parseia o XML NUnit e imprime resumo + cada falha com mensagem e stack trace.

### Requisitos e limitações

- **Editor fechado**: o Library é travado por uma instância; o script detecta e aborta com aviso.
- Caminho do Unity: variável de ambiente `UNITY_PATH` ou o padrão `C:\Program Files\Unity\Hub\Editor\6000.5.7f1\Editor\Unity.exe` (parâmetro `-UnityPath` também funciona).
- Primeira execução é lenta (import + compilação); as seguintes usam o cache do Library.
- `-runTests` é incompatível com `-quit` — o script já cuida disso.

### Saídas

| Onde | O quê |
|---|---|
| Exit code | 0 = tudo verde; 1 = falha (teste vermelho ou erro de execução) |
| `TestResults/<Platform>.xml` | Resultado NUnit completo |
| `Logs/tests-<Platform>.log` | Log do Unity (consultar quando o erro é de compilação, não de teste) |

### Problemas comuns

- "Testes não aparecem/0 testes": asmdef de teste sem `UNITY_INCLUDE_TESTS` em defineConstraints, sem referência aos TestRunners, ou EditMode sem `includePlatforms: ["Editor"]` — modelos corretos em `.claude/rules/testes.md`.
- Exit code ≠ 0 sem XML de resultado: erro de compilação — veja as últimas linhas do log.
- Rodou e "travou": provavelmente compilando na primeira vez; o log cresce enquanto trabalha.
