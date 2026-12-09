# Manual Rápido do LiSpect

**Lista + Espectro.** Um jeito de ver o que existe para fazer e escolher o que fazer hoje, sem cobrança.

## Como abrir o aplicativo
1. Dê dois cliques em `LiSpect.exe` (na mesma pasta deste manual). Se ele não existir ou você mudou o código, rode `build.ps1` (botão direito → Executar com PowerShell) para gerar de novo.
2. A janela abre no canto inferior direito da tela e um ícone verde ✔ aparece na **bandeja do Windows**, ao lado do relógio. Se não estiver visível, clique na setinha `^` da bandeja.
3. Para guardar ou abrir de novo:
   - **Clique no ícone da bandeja** ou use `Ctrl+Alt+L` para mostrar e ocultar.
   - O **X** da janela só oculta, e o app continua rodando.
   - Abrir o `LiSpect.exe` de novo traz a janela que já está aberta.
   - Para fechar de verdade: ☰ → **Fechar aplicativo** (ou botão direito no ícone da bandeja).
4. Para abrir junto com o Windows: ☰ → **Iniciar com o Windows**. Ele abre oculto, só na bandeja.

## Primeiro uso
1. Clique em **☰** (canto superior direito) → **Importar arquivo .txt (escolhe a semana)...** e escolha o `lispect.md`.
2. Informe o **período** (De / Até). O arquivo vale como **modelo semanal** (Segunda a Domingo) e é repetido em cada semana do período. As datas do arquivo são ignoradas. Atalhos: **Só este dia**, **1 semana**, **4 semanas**.
   - Algo pontual: use o mesmo dia em "De" e "Até" (entra só o dia da semana correspondente).
   - Mais adiante: importe de novo com outro período. Se já houver tarefas nesses dias, o app pergunta se sobrescreve ou apenas inclui o que for novo.
   - Na primeira semana do período, os status e anotações do arquivo são mantidos. Nas semanas seguintes tudo começa em ⏳.
3. Use ◀ ▶ para trocar de dia e **Hoje** para voltar ao dia atual.

## Como usar no dia a dia
| Quero... | Faça |
|---|---|
| Desfazer | `Ctrl+Z` ou ☰ → Desfazer última ação (vale para importar, replicar, excluir e marcar dia) |
| Mudar o status | Clique no ícone à esquerda da tarefa: ○ → ◐ → ✔ → ⚠ → ✖. A tecla Espaço faz o mesmo. |
| Ver ou escrever anotações | Duplo clique na tarefa (✎ indica que há anotação) |
| Incluir tarefa | Escolha o bloco na caixa de baixo, digite e tecle Enter. Um `(tópico)` no fim do texto vira o tópico |
| Excluir | Selecione e tecle Delete (ou clique direito → Excluir) |
| Recolher um bloco | Clique no nome do bloco |
| Marcar feriado / sem expediente | ☰ → Marcar este dia |
| Preparar a próxima semana | ☰ → Replicar semana para a próxima |
| Gerar o resumo da Sync | ☰ → Gerar resumo da Sync... → Copiar texto |
| Fazer backup ou editar em massa | ☰ → Exportar semana (.txt), edite e depois use Importar |
| Mudar o dia do lembrete | ☰ → Lembretes e configurações... (padrão: sexta, 16h) |

Os dados ficam em `%AppData%\LiSpect\lispect_dados.txt`. Para abrir a pasta: ☰ → Abrir pasta dos dados.

## Filosofia
- Zero métricas (sem páginas, horas ou porcentagens).
- Zero culpa por não concluir tudo.
- O que vale é o contato diário com as atividades.
- Nada é dívida: o que não foi feito continua ali, no mesmo status.

## Legenda
| Ícone | Significado |
|---|---|
| ⏳ | Não iniciado |
| 💻 | Iniciado (pode ficar vários dias assim) |
| ✔️ | Feito |
| ⚠️ | Impedimento / não entregue (informar o motivo) |
| ❌ | Descartado / não vou fazer |
| 🏖️ | Feriado / dia sem expediente |
| 📅 | Dia |

## Os 3 blocos (nunca mudam de lugar)
1. ⚠️ **Prioritário:** obrigatório / core do trabalho.
2. 👨‍💻 **Iniciativas:** melhorias e projetos voluntários ligados à carreira.
3. 📖 **Desenvolvimento Pessoal:** cardápio flexível de estudos e rodízio de leitura.

Estrutura fixa por fora, escolha livre por dentro.

## Regras de bolso
- Escolha conforme o tempo e a energia do dia.
- Pode conciliar duas ou mais atividades, e não precisa concluir todas.
- Hiperfoco é permitido: o resto fica em ⏳ sem culpa.
- Na sexta, pré-defina só 2 opções por dia no Bloco 3.
- Anotação só se quiser. Se algo não foi entregue, registre o impedimento.

## Sync (segunda e quarta, 11h) — 4 tópicos, tom leve
1. **No que estou trabalhando**
2. **O que fiz / estou fazendo**
3. **Próximos passos**
4. **Impedimentos** (o que tentei, com quem falei)

## Formato do .txt (upload / download)
```
## Segunda - 14.12
# Prioritário
[⏳] Veneer (Maple - Atualizações)
[💻] PDI+ (Refino Prompts) :: Detalhes opcionais da anotação
# Iniciativas
[⏳] CESAR Hub (Tela de Serviços)
# Pessoal
[✔️] Inglês (Curso Online)
```
Regra: `[status] Título (tópico) :: anotação`. O tópico e a anotação são opcionais.

## Template limpo de um dia
```
📅 Dia - DD.MM

⚠️ Bloco Prioritário
[⏳] 

👨‍💻 Bloco Iniciativas
[⏳] 

📖 Bloco Desenvolvimento Pessoal
[⏳] 
```
