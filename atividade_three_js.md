# Inteligência Artificial Aplicada ao Desenvolvimento de Jogos Digitais
**SENAI** | *Conceitos, lógicas, agentes inteligentes e criação de experiências interativas.*

---

## Atividade: Um jogo 3D em um único `.html` com Three.js

### 1. Objetivo
Em duplas, usem IA generativa e a biblioteca **Three.js** para criar um mini game 3D que roda direto no navegador.

#### Ferramentas necessárias:
* **Navegador:** Chrome, Edge ou Firefox
* **Editor:** VS Code ou Bloco de Notas
* **IA:** ChatGPT, Gemini ou Claude
* **Biblioteca:** Three.js via `importmap`

---

### 2. Etapas da Atividade
1. **Mini-GDD:** Escrevam um mini-GDD definindo gênero, mecânica central, condições de vitória e derrota.
2. **Geração de Código:** Gerem o código utilizando um prompt estruturado com 5 componentes.
3. **Execução:** Salvem o arquivo como `index.html` e abram-no diretamente no navegador.
4. **Iteração:** Iterem com novos prompts para corrigir bugs e ajustar a dificuldade do jogo.

---

### 3. Entregáveis e Critérios de Avaliação

#### O que entregar:
* Arquivo `index.html` único que abre no navegador.
* Mini-GDD de uma página.
* Histórico dos prompts utilizados durante o desenvolvimento.

#### Demonstração (Demo):
* Jogar ao vivo e apresentar o prompt que mais ajudou no desenvolvimento.
* **Dica:** Peçam à IA para comentar o código; isso facilita a explicação durante a demonstração.

---

### 4. Requisitos do Jogo

#### Obrigatórios:
- [ ] Cena 3D com câmera, luz e jogador.
- [ ] Controle por teclado (`WASD` ou setas direcionais).
- [ ] Pontuação visível na tela (HUD).
- [ ] Condição de vitória ou derrota definida.

#### Bônus (Opcional):
- [ ] Efeitos sonoros.
- [ ] Tela de *Game Over* com opção de reinício.
- [ ] Efeito de partículas ao coletar uma esfera/item.

---

### 5. Prompt Inicial (Modelo de 5 Componentes)

Utilize a estrutura abaixo como ponto de partida na IA escolhida:

> **[Persona]** Atue como desenvolvedor de jogos especialista em Three.js.
> 
> **[Contexto]** É um mini game 3D para a aula: o jogador é um cubo que coleta esferas em uma arena.
> 
> **[Tarefa]** Implemente movimento com WASD, pontuação e um timer de 60 segundos.
> 
> **[Formato]** Entregue um único `index.html` com HTML, CSS e JS, comentado em português.
> 
> **[Guardrails]** Use só Three.js via importmap, sem outros frameworks nem arquivos externos.

---

### 6. Como Usar o Prompt
1. **Cole o prompt** na IA (ChatGPT, Gemini ou Claude).
2. **Copie o código gerado** para um arquivo chamado `index.html`.
3. **Abra o arquivo** no navegador com um duplo clique.
4. **Depuração:** Se algo quebrar, abra o console do navegador (`F12`), copie a mensagem de erro e peça a correção à IA.

---

### 7. Esqueleto do `index.html` (Estrutura Base)

#### O que cada bloco faz:
* `importmap`: Carrega o Three.js diretamente da internet, sem necessidade de instalação.
* `Scene`: O mundo 3D onde todos os objetos são posicionados.
* `PerspectiveCamera`: O "olho" do jogador, configurado com campo de visão de $75^{\circ}$.
* `WebGLRenderer`: Responsável por desenhar/renderizar a cena na tela do navegador.
* `setAnimationLoop`: Função que se repete a cada quadro (é o *loop* principal do jogo).
* `// TODO`: Indica onde a IA deve completar com a lógica do jogo.

#### Código Base:
```html
<!DOCTYPE html>
<html>
<body style="margin:0">
  <script type="importmap">
    { 
      "imports": {
        "three": "https://esm.sh/three@0.160.0" 
      } 
    }
  </script>
  <script type="module">
    import * as THREE from 'three';

    const scene = new THREE.Scene();
    const camera = new THREE.PerspectiveCamera(75, innerWidth / innerHeight, 0.1, 1000);
    
    const renderer = new THREE.WebGLRenderer();
    renderer.setSize(innerWidth, innerHeight);
    document.body.appendChild(renderer.domElement);

    // TODO: jogador, luz, input e pontuação

    renderer.setAnimationLoop(() => renderer.render(scene, camera));
  </script>
</body>
</html>
```

---

### 8. Avaliação (Total: 10,0 pontos)

| Critério | O que observar | Pontos |
| :--- | :--- | :---: |
| **Jogo funciona** | Abre no navegador sem erros no console (`F12`). | 2,0 |
| **Requisitos do jogo** | Cena 3D, teclado, pontuação e vitória ou derrota (0,5 cada). | 2,0 |
| **Mini-GDD** | Gênero, mecânica central e regras batem com o jogo entregue. | 2,0 |
| **Uso de prompts** | Histórico mostra os 5 componentes e iterações para corrigir e melhorar. | 2,5 |
| **Demo** | Joga ao vivo e explica o prompt que mais ajudou. | 1,5 |
| **Bônus** | Som, tela de game over ou partículas (opcional). | +1,0 |
| **Total** | | **10,0** |

*\*Nota: A avaliação é feita em dupla. Os pontos de bônus apenas compensam eventuais pontos perdidos, não ultrapassando a nota máxima de 10,0.*