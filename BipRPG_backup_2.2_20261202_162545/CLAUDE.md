### BipRPG: regras para a IA
- Unity 6 (URP), C#. Scripts em Assets/_Project/Scripts/<Pasta>.
- Input System: InputSystem.actions.FindAction("Nome").
- Unity 6: Rigidbody.linearVelocity (não velocity).
- Um MonoBehaviour por arquivo, nome da classe = nome do arquivo.
- Campos ajustáveis: public e agrupados com [Header].
- Comentários curtos em português.
- Nunca apague ou renomeie arquivos sem perguntar.
- Para montar cena, prefabs e assets, crie scripts em Assets/_Project/Editor com [MenuItem("BipRPG/...")], use Undo e marque a cena alterada.
- Prefira ligar eventos por código em vez de pedir cliques.
- Erros: leia o Editor.log e corrija.
- No fim, liste o que mudou e o que deve ser testado no Play.

### Personagens
Bip (Player, tag e layer Player) · Arcano Lumen (NPC)
Sentinela Rubra (layer Enemy) · Imperador Rubro (boss)
