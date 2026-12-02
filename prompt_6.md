**PROMPT · cole no chat da IA**

No `Aula1Setup.cs`, crie o menu `"BIP/Aula 1/Criar Animator do Bip"`, que:

* cria `Assets/_Project/Art/Characters/Bip.controller` com o parâmetro float `Speed` e uma Blend Tree 1D: Idle em 0, Andar em 0.5, Correr em 1;

* procura os clipes no FBX do Bip pelo nome (idle, walk, run e variações em português); clipe que não achar fica vazio e vira um aviso no Console;

* atribui o controller ao Animator do objeto selecionado e liga esse Animator no campo `animator` do `PlayerMovement`.

Use a API `UnityEditor.Animations`.