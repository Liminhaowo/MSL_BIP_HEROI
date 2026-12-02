# BIP: A Última Centelha — RPG 3D (Unity 6)

**Formato:** 5 Aulas | **Carga Horária:** 4 horas por aula (20 horas totais)  
*Do cenário em greybox à batalha final: herói, mago, sentinelas com NavMesh e um boss com árvore de estados.*

---

## 1. A História: Engrenópolis perdeu a luz

### Ato I: A Queda
O **Núcleo Aurora** alimenta todos os robôs de Engrenópolis. O **Imperador Rubro**, ex-capitão da guarda, rouba o Núcleo e o corrompe na Forja Carmesim. As Sentinelas ganham olhos vermelhos e passam a obedecê-lo.

### Ato II: O Chamado
**Bip**, um pequeno robô de manutenção com bateria antiga e desligada da rede, é o único que escapa da corrupção. O mago **Arcano Lumen** revela seu destino e lhe ensina o **Pulso de Luz**.

### Ato III: A Centelha
Bip atravessa o Pátio das Sentinelas, invade a Forja e enfrenta o Imperador. Ao vencer, devolve o Núcleo ao seu lugar e a luz azul volta a acender a cidade.

* **Tema:** Coragem não depende de tamanho. O menor robô da cidade é quem a salva.
* **Gancho de jogo:** O *Pulso de Luz* que Lumen ensina na Aula 2 é a única forma de atordoar o boss na Aula 4.

---

## 2. O Cenário (Três zonas em linha, do seguro ao perigoso)

### Zona 1: Tutorial — Vila Engrenagem
* **Clima:** Oficinas, engrenagens gigantes e luz azul suave. Música calma.
* **Jogabilidade:** Andar, pular, conversar e treinar ataques num boneco de treino.
* **Quem está lá:** Arcano Lumen, na torre da praça.

### Zona 2: Desafio — Pátio das Sentinelas
* **Clima:** Muralhas de metal, holofotes vermelhos e caixas espalhadas.
* **Jogabilidade:** Evitar ou enfrentar guardas que patrulham rotas fixas.
* **Quem está lá:** 4 a 6 Sentinelas Rubras com NavMesh.

### Zona 3: Clímax — Forja Carmesim
* **Clima:** Arena circular sobre fendas de lava, faíscas e tambores pesados.
* **Jogabilidade:** Batalha final com 4 pilares de cobertura e portão que se fecha.
* **Quem está lá:** O Imperador Rubro, guardando o Núcleo.

---

## 3. Os Personagens (Quatro papéis, quatro sistemas para aprender)

| Papel | Personagem | Descrição e Função |
| :--- | :--- | :--- |
| **Herói (Player)** | **Bip** | Robô de manutenção com bateria antiga, o único imune à corrupção. |
| **NPC Mago** | **Arcano Lumen** | Guardião da Vila. Conta a história e ensina o *Pulso de Luz*. |
| **Guardas (NavMesh)** | **Sentinela Rubra** | Guarda corrompida. Patrulha e persegue o Bip quando o vê. |
| **Boss** | **Imperador Rubro** | Ex-capitão da guarda. Roubou o Núcleo Aurora e domina a Forja. |

---

## 4. Boss: Imperador Rubro (Árvore de Estados)

A lógica do chefe funciona como um superestado de **Combate** dividido em duas fases, além dos estados de transição e vulnerabilidade:

* **Adormecido:** Aguarda o Bip entrar na arena.
* **Despertar:** Cutscene de $6\text{ s}$ quando Bip entra.
* **COMBATE (Superestado):**
  * **Fase 1 ($\text{HP} > 50\%$):**
    * *Perseguir:* Ativado quando distância $> 4\text{ m}$.
    * *Golpe de Escudo:* Ativado quando distância $\le 4\text{ m}$.
    * *Investida:* Ativado quando longe ($> 10\text{ m}$), com recarga de $6\text{ s}$.
  * **Transição ($\text{HP} \le 50\%$):** Executa um *Rugido* para entrar na Fase 2.
  * **Fase 2 ($\text{HP} \le 50\%$):**
    * *Chuva de Espinhos:* Área marcada no chão, a cada $8\text{ s}$.
    * *Invocar Sentinelas:* Chama 2 guardas (apenas uma vez).
    * *Investida Dupla:* Executa duas investidas seguidas.
* **Atordoado:** Ocorre ao receber o *Pulso de Luz* logo após uma *Investida*. Dura $3\text{ s}$ e o boss recebe dano $\times 2$ (retorna ao combate após o tempo).
* **Morte:** Quando $\text{HP} = 0$, solta o Núcleo Aurora.

---

## 5. Roteiro da Batalha Final (Na Forja Carmesim)

1. **Portão se fecha:** Um *Trigger* na entrada tranca a arena. A música para, criando silêncio antes da luta.
2. **Despertar:** Cutscene curta com *Timeline*: a câmera sobe do pé à coroa do Imperador.
3. **Fase 1 (Aprender):** Golpe e Investida com aviso claro. O jogador descobre a janela do *Pulso de Luz*.
4. **Rugido (Virada):** Com $50\%$ de vida: $2\text{ s}$ invulnerável, a arena acende em vermelho e a música acelera.
5. **Fase 2 (Dominar):** Espinhos no chão e 2 Sentinelas invocadas. Os pilares racham e a cobertura acaba.
6. **Vitória:** O Núcleo volta ao lugar, a luz azul retorna e Lumen agradece o Bip.

**Regras de Design do Encontro:**
* Todo ataque avisa pelo menos $1\text{ s}$ antes.
* Checkpoint na porta: morrer custa menos de $30\text{ s}$.
* Duração alvo da luta: $3$ a $5$ minutos.

---

## 6. Cronograma de Aulas (4 horas por aula)

### Aula 1: Fundamentos — Projeto, cenário e o herói em movimento
* **0h - 1h | Projeto e importação:**
  * Instalar Unity Hub e Unity 6 LTS, template 3D (URP).
  * Criar pastas: `Art`, `Prefabs`, `Scenes`, `Scripts`.
  * Importar os FBX e conferir a escala ($1\text{ un} = 1\text{ m}$).
  * Versionar com Git e o `.gitignore` da Unity.
* **1h - 2h | Cenário em greybox:**
  * Instalar *ProBuilder* e montar as 3 zonas com blocos.
  * Estrutura: Vila $\rightarrow$ Pátio $\rightarrow$ Forja em linha reta.
  * Luz azul na Vila, vermelha na Forja.
  * Salvar a cena como `Scenes/Main`.
* **2h - 3h | Controle do Bip:**
  * `CharacterController` no prefab do Bip.
  * *Input System*: ações `Move`, `Jump` e `Attack`.
  * Script `PlayerMovement`: andar relativo à câmera.
  * *Cinemachine*: câmera de terceira pessoa.
* **3h - 4h | Animação e teste:**
  * *Animator* com *Blend Tree*: Idle, Andar, Correr.
  * Script envia o parâmetro `Speed` ao Animator.
  * *Playtest*: o Bip cruza as 3 zonas sem cair.
  * *Tarefa de casa:* Desenhar o mapa no papel.
* **Entregável:** Cena jogável com o Bip andando e animado pelo cenário em greybox.

---

### Aula 2: NPC e Combate — O mago Lumen, diálogo e os ataques do Bip
* **0h - 1h | Sistema de vida:**
  * Script `Health`: vida, `TakeDamage()` e evento `OnDeath`.
  * Um único script `Health` serve para Bip, guardas e boss.
  * Barra de vida do Bip com *UI Slider*.
  * Configurar *Tags* (`Player`, `Enemy`) e *Layers* de física.
* **1h - 2h | Lumen e interação:**
  * Posicionar Lumen na Vila com animação Idle.
  * `SphereCollider` com `Is Trigger` em volta dele.
  * Ao entrar no trigger, mostrar *"Pressione E"*.
  * Ação `Interact` chama o script `Interactable`.
* **2h - 3h | Diálogo e missão:**
  * `ScriptableObject` `DialogueData`: nome e falas.
  * Caixa de diálogo com *TextMeshPro*, avança com `E`.
  * No fim, Lumen libera o *Pulso de Luz*.
  * Flag de missão: *"Ir ao Pátio das Sentinelas"*.
* **3h - 4h | Ataques do Bip:**
  * Golpe: hitbox ligada por *Animation Event*.
  * Pulso de Luz: projétil com `Rigidbody`, recarga de $2\text{ s}$.
  * Partícula simples no impacto.
  * Testar dano num boneco de treino.
* **Entregável:** Bip conversa com Lumen, ganha o Pulso de Luz e derruba o boneco de treino.

---

### Aula 3: Inteligência Artificial — Sentinelas que patrulham com NavMesh
* **0h - 1h | Preparar a NavMesh:**
  * Instalar o pacote *AI Navigation*.
  * `NavMeshSurface` no Pátio e clicar em *Bake*.
  * Conferir a área azul andável na Scene.
  * Caixas com `NavMeshObstacle` e `Carve` ligado.
* **1h - 2h | Patrulha:**
  * `NavMeshAgent` na Sentinela: configurar `speed` e `stoppingDistance`.
  * *Waypoints*: objetos vazios numa lista.
  * `SetDestination` para o próximo ponto, em loop.
  * Animação Andar ligada a `agent.velocity`.
* **2h - 3h | Visão e estados:**
  * `Enum`: `Patrulha`, `Suspeita`, `Perseguir`, `Atacar`, `Retornar`.
  * Visão: distância + ângulo do cone + `Raycast`.
  * `Switch` no `Update` chama a função de cada estado.
  * *Gizmos* desenham o cone de visão no editor.
* **3h - 4h | Combate e ajuste:**
  * Atacar a $2\text{ m}$ ou menos, com recarga de $1,5\text{ s}$.
  * Perdeu o Bip por $4\text{ s}$: voltar ao waypoint.
  * Salvar como prefab e espalhar 4 a 6 no Pátio.
  * *Playtest* e ajuste de velocidade e visão.
* **Entregável:** Pátio com Sentinelas que patrulham, desconfiam, perseguem e lutam.

---

### Aula 4: O Boss — Imperador Rubro e sua árvore de estados
* **0h - 1h | Arquitetura:**
  * Desenhar a árvore de estados no quadro antes de codar.
  * Interface `IState`: `Enter()`, `Tick()`, `Exit()`.
  * `BossStateMachine` guarda e troca o estado atual.
  * Uma classe por estado, numa pasta própria.
* **1h - 2h | Fase 1:**
  * Perseguir com `NavMeshAgent`.
  * Golpe de Escudo a $4\text{ m}$ ou menos.
  * Investida acima de $10\text{ m}$: aviso de $1\text{ s}$ e avanço.
  * Animator com triggers `Strike` e `Charge`.
* **2h - 3h | Fase 2 e virada:**
  * HP a $50\%$: Rugido, $2\text{ s}$ invulnerável, troca de fase.
  * Chuva de Espinhos: marcas no chão, dano após $1\text{ s}$.
  * Invocar 2 Sentinelas (prefab da Aula 3).
  * Investida Dupla: repetir a Investida duas vezes.
* **3h - 4h | Atordoado e morte:**
  * Pulso de Luz após Investida: Atordoado $3\text{ s}$, dano $\times 2$.
  * Morte: desliga a IA, toca animação, solta o Núcleo.
  * Teclas de debug para forçar cada estado.
  * Testar numa cena separada só com o boss.
* **Entregável:** Boss com as duas fases funcionando numa cena de teste.

---

### Aula 5: Batalha Final — A luta na Forja, polimento e build
* **0h - 1h | Arena e entrada:**
  * Forja: arena circular com 4 pilares de cobertura.
  * Trigger na entrada fecha o portão.
  * Checkpoint na porta: Lumen recupera a vida do Bip.
  * Levar o boss da cena de teste para a cena `Main`.
* **1h - 2h | Cutscene e interface:**
  * *Timeline* + *Cinemachine*: cena do Despertar.
  * Barra de vida do boss no topo, com o nome.
  * Música de combate entra após a cutscene.
  * Arena fica vermelha no Rugido (Fase 2).
* **2h - 3h | Sensação de impacto (Game Feel):**
  * Faíscas no acerto e aura vermelha na Fase 2.
  * *Hit-stop* de $0,05\text{ s}$ e tremor de câmera (*screen shake*).
  * Sons: golpe, investida, rugido e vitória.
  * Conferir: todo ataque avisa $1\text{ s}$ antes.
* **3h - 4h | Fim de jogo e entrega:**
  * Vitória: Núcleo restaurado, luz azul volta.
  * Derrota: reiniciar no checkpoint da porta.
  * *Playtest* em duplas com ficha de feedback.
  * Gerar a build e apresentar para a turma.
* **Entregável:** Jogo completo em build, da Vila Engrenagem até a vitória sobre o Imperador.