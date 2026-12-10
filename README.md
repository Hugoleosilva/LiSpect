# LiSpect

**Lista + Espectro.** Um organizador semanal leve para Windows (em C# / WinForms), criado sob medida para pessoas neurodivergentes — especialmente com **TEA (Autismo)**, **TDAH** ou os dois combinados (**AuDHD**).

> **Filosofia:** Zero métricas rígidas, zero porcentagens, zero culpa por não concluir tudo e foco no contato diário com as atividades.

---

## Por que o LiSpect existe?

Muitos aplicativos de produtividade funcionam como ferramentas de cobrança: exigem metas numéricas ("ler 20 páginas", "completar 80% da semana"), acumulam "dívidas" para o dia seguinte e geram ansiedade ou paralisia quando a energia oscila.

O **LiSpect** nasceu da necessidade real de quem vive o conflito do **AuDHD**: precisar de estrutura previsível (TEA) e, ao mesmo tempo, de flexibilidade e variedade para acompanhar o foco do dia (TDAH).

### Como ele ajuda cada perfil

| Perfil | O que costuma atrapalhar | Como o LiSpect resolve |
|---|---|---|
| **TEA (Autismo)** | Falta de clareza nas prioridades, dificuldade de transição entre contextos e estresse quando a rotina foge do planejado. | Separação fixa em **3 blocos claros** e marcadores visuais diretos, trazendo previsibilidade do que é obrigação versus tempo livre. |
| **TDAH** | Paralisia diante de listas gigantes, tédio com rotina rígida e culpa por não terminar tudo no mesmo dia. | Mentalidade flexível (*"faço o que der"*), blocos recolhíveis para reduzir poluição visual e liberdade para escolher o que engaja mais no dia. |
| **AuDHD (TEA + TDAH)** | O conflito entre precisar de estrutura fixa e precisar de liberdade de escolha. | **Estrutura fixa por fora, escolha livre por dentro:** os 3 blocos nunca mudam de lugar, mas o que você faz dentro deles se adapta à sua energia do dia. |

### Por que sem métricas e porcentagens?
- **Evita o pensamento "tudo ou nada":** 5 minutos de leitura ou 1 página já valem o check.
- **Reduz a fricção de entrada:** menos energia gasta gerenciando a lista e mais energia na execução.
- **Protege contra culpa e burnout:** dias de hiperfoco ou dias de baixa energia acontecem; o que não foi feito apenas continua lá, sem acumular "atraso".

---

## Os 3 Blocos do Método

1. **Prioritário** — Obrigatório / Core do trabalho.
2. **Iniciativas** — Melhorias, extras e projetos ligados à carreira.
3. **Desenvolvimento Pessoal** — Cardápio flexível de estudos e leituras (sem obrigação de fazer tudo no mesmo dia).

---

## Principais Recursos

- **Ultra-leve e discreto:** aplicativo nativo para Windows (`.exe` único, sem banco de dados), com ícone na bandeja do sistema ao lado do relógio.
- **Mostrar/ocultar rápido:** clique no ícone da bandeja ou use o atalho global `Ctrl+Alt+L`. Opção de ficar **sempre visível no topo** e de **iniciar com o Windows**.
- **Ciclo de status com 1 clique:** clique no ícone à esquerda da tarefa (ou pressione `Espaço`) para alternar entre:
  - `○` Não iniciado (`⏳`)
  - `◐` Iniciado (`💻`) — permanece como *Iniciado* nos dias seguintes da semana até ser concluído
  - `✔` Feito (`✔️`)
  - `⚠` Impedimento / não entregue (`⚠️`)
  - `✖` Descartado (`❌`)
- **Anotações sem poluição visual:** o tópico entre parênteses aparece na lista; os detalhes completos só aparecem ao dar duplo clique na atividade.
- **Importar e exportar `.txt`:** importe um arquivo semanal como modelo (escolhendo o período **De / Até**, para 1 dia pontual, 1 semana ou várias semanas) ou exporte a semana para editar em texto.
- **Replicar semana:** copie a semana atual para a próxima com 1 clique, voltando todos os status para *Não iniciado*.
- **Feriados e dias sem expediente:** reconhece feriados nacionais brasileiros automaticamente (incluindo Carnaval, Sexta-feira Santa e Corpus Christi) e permite marcar qualquer dia como *sem expediente* ou *somente desenvolvimento pessoal*.
- **Resumo para Daily / Sync:** gera automaticamente um resumo leve e pronto para copiar nos 4 tópicos clássicos (*No que estou trabalhando*, *O que fiz/estou fazendo*, *Próximos passos* e *Impedimentos*).
- **Lembretes:** notificação configurável para organizar a próxima semana (padrão: sexta-feira às 16h) e lembrete de Sync (segunda e quarta às 10h50).
- **Desfazer (`Ctrl+Z`):** desfaz importações, replicações, exclusões e alterações de dia.

---

## Como Baixar, Abrir e Executar

### Opção 1 — Executar direto (mais rápida)
1. Baixe o arquivo **`LiSpect.exe`** diretamente deste repositório (ou na aba **Releases**, se disponível).
2. Coloque o `LiSpect.exe` em uma pasta de sua preferência (por exemplo, `Documentos\LiSpect`).
3. Dê dois cliques em **`LiSpect.exe`**.
   - *Obs.: se o Windows exibir o aviso do SmartScreen ("O Windows protegeu o computador"), clique em **Mais informações** → **Executar assim mesmo**.*
4. A janela abrirá no canto inferior direito da tela e um ícone verde `✔` aparecerá na **bandeja do sistema** (ao lado do relógio).

### Opção 2 — Compilar a partir do código-fonte (sem instalar SDK)
O LiSpect é compilado usando o próprio compilador C# nativo do Windows (`.NET Framework 4`), sem precisar instalar Visual Studio nem .NET SDK:

```powershell
git clone https://github.com/Hugoleosilva/LiSpect.git
cd LiSpect
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

Isso gerará o arquivo `LiSpect.exe` na pasta do projeto.

---

## Como Usar no Dia a Dia

| Ação | Como fazer |
|---|---|
| **Mostrar / ocultar janela** | Clique no ícone verde na bandeja ou pressione `Ctrl+Alt+L` |
| **Trocar de dia** | Botões `◀` / `▶` ou **Hoje** no topo |
| **Mudar status da tarefa** | Clique no ícone à esquerda da tarefa (ou tecla `Espaço`) |
| **Abrir ou editar anotações** | Duplo clique na tarefa (`✎` indica que há anotação salva) |
| **Adicionar tarefa (pontual ou período)** | Escolha o bloco na caixa inferior, digite a tarefa e pressione `Enter` — escolha **Só este dia**, **Resto semana**, **1 semana**, **4 semanas** ou um intervalo **De / Até** (texto entre `(...)` vira o tópico) |
| **Repetir tarefa já existente** | Clique com botão direito na tarefa → *Repetir em um período...* |
| **Excluir tarefa** | Selecione e pressione `Delete` (ou botão direito → *Excluir*) — se aparecer em vários dias, escolha **Só deste dia**, **Deste dia em diante** ou **De todos os dias** |
| **Rascunhos / ideias rápidas** | Clique no ícone `✎` no topo (ou `☰` → *Rascunhos / ideias rápidas...*) para anotar ideias soltas e depois clicar em **Virar atividade...** |
| **Recolher / expandir bloco** | Clique no título do bloco (modo foco) |
| **Desfazer última ação** | `Ctrl+Z` ou `☰` → *Desfazer última ação* |
| **Fechar o aplicativo de verdade** | `☰` → *Fechar aplicativo* (o botão `X` apenas oculta para a bandeja) |

Os dados são salvos localmente em um único arquivo de texto simples em `%AppData%\LiSpect\lispect_dados.txt`, facilitando backups.

Consulte também o [Manual Rápido do LiSpect](docs/MANUAL_LISPECT.md) e o arquivo [exemplo_semana.txt](docs/exemplo_semana.txt) para testar a importação.

---

## Passo a Passo Visual

### 1. Tela inicial limpa
Ao abrir o `LiSpect.exe`, você vê a estrutura fixa dos **3 blocos** (*Prioritário*, *Iniciativas* e *Desenvolvimento Pessoal*), navegação entre dias no topo e adição rápida no rodapé.

![Tela inicial do LiSpect](docs/prints/01-tela-inicial.png)

### 2. Menu de opções e ações rápidas
No botão `☰` (ou clicando com o botão direito no ícone da bandeja) ficam as ações de dia, desfazer (`Ctrl+Z`), replicar semana, resumo da Sync, importação/exportação, lembretes, *Sempre visível no topo* e *Iniciar com o Windows*.

![Menu de opções](docs/prints/02-menu-opcoes.png)

### 3. Feriados e modos do dia
Em **Marcar este dia**, você define se o dia é normal, feriado/sem expediente (sem tarefas), somente desenvolvimento pessoal ou automático (respeitando feriados nacionais).

![Marcar este dia](docs/prints/03-marcar-dia.png)

### 4. Preparando ou editando um arquivo `.txt` semanal
Você pode montar sua semana em texto simples (sem precisar colocar datas) seguindo o modelo de [docs/exemplo_semana.txt](docs/exemplo_semana.txt).

![Modelo de arquivo .txt](docs/prints/04-arquivo-txt-modelo.png)

### 5. Importação por período (`De / Até`)
Ao importar o `.txt`, basta escolher o período desejado — um dia pontual (**Só este dia**), **1 semana**, **4 semanas** ou qualquer intervalo personalizado.

![Importar por período](docs/prints/05-importar-periodo.png)

### 6. Lista preenchida nos 3 blocos
Após importar, todas as atividades já aparecem distribuídas nos 3 blocos com seus tópicos entre parênteses.

![Lista importada](docs/prints/06-lista-importada.png)

### 7. Modo foco (recolher blocos)
Clique no nome de qualquer bloco para recolher o que não está usando agora e reduzir a poluição visual.

![Modo foco recolhendo blocos](docs/prints/07-modo-foco.png)

### 8. Fins de semana mais leves
Nos sábados e domingos, o foco fica apenas no bloco de **Desenvolvimento Pessoal** (ou totalmente livre, sem cobrança).

![Fim de semana](docs/prints/08-fim-de-semana.png)

### 9. Status e edição da atividade
Dê duplo clique em qualquer item para editar título, tópico e escolher o status (*Não iniciado*, *Iniciado*, *Feito*, *Impedimento / não entregue* ou *Descartado*).

![Edição de status](docs/prints/09-editar-status.png)

### 10. Anotações detalhadas (sem poluir a lista)
Registre o que foi feito, próximos passos ou impedimentos no campo de anotações. Na lista principal aparece apenas um ícone discreto `✎` indicando que há detalhes salvos.

![Anotações da atividade](docs/prints/10-anotacoes.png)

### 11. Linguagem visual dos status
Leitura imediata do andamento do dia: `✔` Feito (com `✎` de anotação), `◐` Iniciado, `⚠` Impedimento, `✖` Descartado (riscado) e `○` Não iniciado.

![Status visuais e impedimento](docs/prints/11-status-e-impedimento.png)

![Status visuais na lista](docs/prints/12-status-visuais.png)

### 12. Exportar a semana em `.txt`
Em **Exportar semana (.txt)...**, você salva toda a semana atual em um arquivo de texto organizado — útil para backup ou edição rápida no Bloco de Notas.

![Exportar semana em .txt](docs/prints/13-exportar-semana.png)

![Arquivo .txt exportado](docs/prints/14-arquivo-exportado.png)

### 13. Resumo automático para Daily / Sync
Em **Gerar resumo da Sync...**, o LiSpect monta um texto leve nos 4 tópicos clássicos (*No que estou trabalhando*, *O que fiz / estou fazendo*, *Próximos passos* e *Impedimentos*) com botão **Copiar texto**.

![Resumo da Sync](docs/prints/15-sync-resumo.png)

---

## Estrutura do Repositório

```text
LiSpect/
├── src/
│   ├── Models.cs           # Estrutura de dados, parser/serializador .txt e feriados
│   ├── Dialogs.cs          # Janelas auxiliares (edição, importação, lembretes, Sync)
│   ├── DarkControls.cs     # Controles customizados no tema escuro (ComboBox e caixas de diálogo)
│   └── MainForm.cs         # Janela principal, bandeja do sistema, atalho global e lembretes
├── docs/
│   ├── MANUAL_LISPECT.md   # Manual rápido de referência e regras do método
│   ├── exemplo_semana.txt  # Modelo de arquivo .txt para testar a importação
│   └── prints/             # Prints explicativos para o README
├── build.ps1               # Script de compilação usando csc.exe nativo do Windows
├── LiSpect.exe             # Executável pronto para uso no Windows
└── README.md               # Documentação principal do projeto
```

---

## Licença

Projeto aberto para uso pessoal e comunitário. Sinta-se à vontade para adaptar ao seu ritmo.
