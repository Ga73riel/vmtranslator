# VMTranslator - Parte 1 (Nand2Tetris Project 07)

Implementacao do tradutor VM -> Assembly Hack para a Parte 1 da atividade pratica.

## Integrantes

Preencha obrigatoriamente antes da entrega:

- Nome completo 1 - RA/matricula:
- Nome completo 2 - RA/matricula:

## Linguagem e Versao

- Linguagem: C#
- Plataforma: .NET 8 (Target Framework: net8.0)

Opcional (justificativa da linguagem):

- C# foi escolhido pela tipagem estatica, boa organizacao em classes/modulos e facilidade de manutencao.

## Funcionalidades Implementadas (Parte 1)

### Comandos de memoria

- `push` para os segmentos: `constant`, `local`, `argument`, `this`, `that`, `temp`, `pointer`, `static`
- `pop` para os segmentos: `local`, `argument`, `this`, `that`, `temp`, `pointer`, `static`

### Operacoes aritmeticas e logicas

- Aritmeticas: `add`, `sub`, `neg`
- Logicas/relacionais: `eq`, `gt`, `lt`, `and`, `or`, `not`

## Estrutura do Projeto

- `Parser/` - leitura e tokenizacao dos comandos `.vm`
- `CodeWriter/` - geracao de codigo `.asm` Hack
- `Program.cs` - orquestracao da traducao (entrada `.vm` -> saida `.asm`)
- `Models/` - modelos auxiliares

## Como Compilar

Requisitos:

- .NET SDK 8.0 instalado

Comando:

```bash
dotnet build
```

## Como Executar

Uso:

```bash
dotnet run -- <arquivo.vm>
```

Exemplos:

```bash
dotnet run -- ArithmeticTest.vm
dotnet run -- Teste.vm
```

A saida gerada tera o mesmo nome do arquivo de entrada, com extensao `.asm`.

## Exemplo de Uso (Fluxo de Teste)

1. Traduzir o arquivo VM:

```bash
dotnet run -- MemoryAccess/BasicTest/BasicTest.vm
```

2. Abrir o CPUEmulator do Nand2Tetris.
3. Carregar o script `MemoryAccess/BasicTest/BasicTest.tst`.
4. Executar e comparar `BasicTest.out` com `BasicTest.cmp`.

## Validacao Recomendada

Casos minimos sugeridos pela atividade:

- `StackArithmetic/SimpleAdd`
- `MemoryAccess/BasicTest`

## Versionamento

Para atender ao criterio da atividade:

- manter commits atomicos
- usar mensagens descritivas
- manter pelo menos 5 commits significativos no historico