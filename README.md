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
| **Adicionar tarefa rápida** | Escolha o bloco na caixa inferior, digite a tarefa e pressione `Enter` (texto entre `(...)` no final vira o tópico) |
| **Excluir tarefa** | Selecione e pressione `Delete` (ou clique com botão direito → *Excluir*) |
| **Recolher / expandir bloco** | Clique no título do bloco (modo foco) |
| **Desfazer última ação** | `Ctrl+Z` ou `☰` → *Desfazer última ação* |
| **Fechar o aplicativo de verdade** | `☰` → *Fechar aplicativo* (o botão `X` apenas oculta para a bandeja) |

Os dados são salvos localmente em um único arquivo de texto simples em `%AppData%\LiSpect\lispect_dados.txt`, facilitando backups.

Consulte também o [Manual Rápido do LiSpect](docs/MANUAL_LISPECT.md) e o arquivo [exemplo_semana.txt](docs/exemplo_semana.txt) para testar a importação.

---

## Passo a Passo Visual (Prints)

> *(Seção preparada para receber os prints da interface — basta salvar as imagens na pasta `docs/prints/` com os nomes abaixo.)*

### 1. Tela principal e organização em 3 blocos
Visão limpa do dia atual com os blocos *Prioritário*, *Iniciativas* e *Desenvolvimento Pessoal*, status por clique e inclusão rápida no rodapé.

![Tela principal do LiSpect](docs/prints/01-tela-principal.png)

### 2. Menu de opções e ações rápidas
Acesso a feriados, replicação de semana, resumo da Sync, importação/exportação, lembretes, *Sempre visível no topo* e *Iniciar com o Windows*.

![Menu do LiSpect](docs/prints/02-menu.png)

### 3. Importação de arquivo `.txt` por período
Escolha um arquivo modelo (como `docs/exemplo_semana.txt`) e defina o intervalo **De / Até** — seja para um único dia, 1 semana ou 4 semanas.

![Importação por período](docs/prints/03-importar-periodo.png)

### 4. Anotações detalhadas por atividade
Duplo clique em qualquer atividade abre o título, tópico resumido, status e campo livre de anotações.

![Atividade e anotações](docs/prints/04-anotacoes.png)

### 5. Resumo automático para Daily / Sync
Gera um texto leve e direto nos 4 tópicos da Sync com botão de cópia rápida.

![Resumo da Sync](docs/prints/05-sync.png)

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
