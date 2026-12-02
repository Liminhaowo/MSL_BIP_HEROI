Crie `Scripts/Player/PlayerMovement.cs`:

* anda com a ação Move relativa à câmera (ignorando o Y da câmera), velocidade 5;

* vira suavemente para a direção do movimento;

* pula com Jump (altura 1,2 m) só no chão, com gravidade -20;

* campos public: `speed`, `jumpHeight`, `gravity`, `cam` (se vazio, usa `Camera.main`) e `animator`;

* envia ao Animator o float `Speed` (0 parado, 1 correndo) com suavização, só se houver animator.

No `Aula1Setup.cs`, crie o menu `"BIP/Aula 1/Configurar Bip"`, que no objeto selecionado: põe a tag `Player`, cria a layer `Player` se faltar e a aplica, adiciona um `CharacterController` ajustado ao tamanho do modelo e o `PlayerMovement`.