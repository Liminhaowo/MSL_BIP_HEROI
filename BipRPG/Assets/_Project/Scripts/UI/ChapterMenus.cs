using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-90)]
public sealed class ChapterMenus : MonoBehaviour
{
    private enum ScreenState { Main, Playing, Pause, Controls, Settings, Defeat, Victory }
    private ScreenState state = ScreenState.Main;
    private ScreenState returnTo;
    private static bool skipMain;
    private BipCamera cameraController;
    private Texture2D menuBackground;
    private AetherMenuStage menuStage;
    private GUIStyle title, subtitle, body, small, button, rank;
    private int selected;
    private float enteredAt;
    public static bool BlocksGameplay { get; private set; }
    public bool IsMainMenu => state == ScreenState.Main || ((state == ScreenState.Controls || state == ScreenState.Settings) && returnTo == ScreenState.Main);
    public static bool JustClosed => Time.frameCount <= closedFrame;
    private static int closedFrame = -1;

    private void Start()
    {
        cameraController = Camera.main != null ? Camera.main.GetComponent<BipCamera>() : null;
        menuBackground = Resources.Load<Texture2D>("Aether/MenuBackground");
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            menuStage = gameObject.AddComponent<AetherMenuStage>();
            if (!menuStage.Initialize(player.transform)) { Destroy(menuStage); menuStage = null; }
        }
        if (skipMain) { skipMain = false; SetState(ScreenState.Playing); }
        else SetState(ScreenState.Main);
    }
    private void Update()
    {
        ChapterProgression chapter = ChapterProgression.Instance;
        if (state == ScreenState.Playing && chapter != null)
        {
            if (chapter.Stage == ChapterStage.PlayerDefeated) { SetState(ScreenState.Defeat); return; }
            if (chapter.Stage == ChapterStage.ChapterCompleted) { SetState(ScreenState.Victory); return; }
        }
        Keyboard keys = Keyboard.current;
        if (keys == null) return;
        if (keys.escapeKey.wasPressedThisFrame)
        {
            if (state == ScreenState.Playing && (chapter == null || !chapter.GameplayLocked)) SetState(ScreenState.Pause);
            else if (state == ScreenState.Pause) SetState(ScreenState.Playing);
            else if (state == ScreenState.Controls || state == ScreenState.Settings) SetState(returnTo);
            return;
        }
        if (state == ScreenState.Playing) return;
        int count = state == ScreenState.Main ? 4 : state == ScreenState.Pause ? 5 : state == ScreenState.Settings ? 4 : state == ScreenState.Controls ? 1 : 2;
        if (keys.downArrowKey.wasPressedThisFrame || keys.sKey.wasPressedThisFrame) { selected = (selected + 1) % count; if (AetherSoundscape.Instance != null) AetherSoundscape.Instance.Selection(); }
        if (keys.upArrowKey.wasPressedThisFrame || keys.wKey.wasPressedThisFrame) { selected = (selected + count - 1) % count; if (AetherSoundscape.Instance != null) AetherSoundscape.Instance.Selection(); }
        if (state == ScreenState.Settings)
        {
            float direction = keys.rightArrowKey.wasPressedThisFrame ? 1f : keys.leftArrowKey.wasPressedThisFrame ? -1f : 0f;
            if (direction != 0f && selected == 0 && cameraController != null) cameraController.sensitivity = Mathf.Clamp(cameraController.sensitivity + direction * 0.02f, 0.02f, 0.4f);
            if (direction != 0f && selected == 1) AetherSoundscape.SaveVolume(AudioListener.volume + direction * 0.05f);
        }
        if (keys.enterKey.wasPressedThisFrame || keys.numpadEnterKey.wasPressedThisFrame || keys.spaceKey.wasPressedThisFrame) Activate(selected);
    }
    private void Activate(int index)
    {
        if (AetherSoundscape.Instance != null) AetherSoundscape.Instance.Confirm();
        if (state == ScreenState.Main)
        {
            if (index == 0) { ChapterStatistics.NewCampaign(); SetState(ScreenState.Playing); }
            else if (index == 1) { returnTo = state; SetState(ScreenState.Controls); }
            else if (index == 2) { returnTo = state; SetState(ScreenState.Settings); }
            else Quit();
        }
        else if (state == ScreenState.Pause)
        {
            if (index == 0) SetState(ScreenState.Playing);
            else if (index == 1) { returnTo = state; SetState(ScreenState.Controls); }
            else if (index == 2) { returnTo = state; SetState(ScreenState.Settings); }
            else if (index == 3) Restart(false);
            else MainMenu();
        }
        else if (state == ScreenState.Controls) SetState(returnTo);
        else if (state == ScreenState.Settings)
        {
            if (index == 2) Screen.fullScreen = !Screen.fullScreen;
            else if (index == 3) SetState(returnTo);
        }
        else if (state == ScreenState.Defeat || state == ScreenState.Victory)
        {
            if (index == 0) Restart(false); else MainMenu();
        }
    }
    private void SetState(ScreenState next)
    {
        state = next;
        if (menuStage != null) menuStage.SetVisible(next == ScreenState.Main);
        selected = 0;
        enteredAt = Time.unscaledTime;
        BlocksGameplay = state != ScreenState.Playing;
        Time.timeScale = BlocksGameplay ? 0f : 1f;
        if (!BlocksGameplay) closedFrame = Time.frameCount + 1;
        if (cameraController != null) cameraController.SetMenuCursor(BlocksGameplay);
        else { Cursor.lockState = BlocksGameplay ? CursorLockMode.None : CursorLockMode.Locked; Cursor.visible = BlocksGameplay; }
    }
    private void Restart(bool fresh)
    {
        if (fresh) ChapterStatistics.NewCampaign(); else ChapterStatistics.Restarted();
        Time.timeScale = 1f; skipMain = true; BlocksGameplay = false;
        SceneManager.LoadScene("Main");
    }
    private void MainMenu()
    {
        Time.timeScale = 1f; skipMain = false; BlocksGameplay = false;
        SceneManager.LoadScene("Main");
    }
    private static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    private void Styles()
    {
        if (title != null) return;
        title = Style(78, FontStyle.Bold, TextAnchor.MiddleLeft, AetherPalette.White);
        subtitle = Style(22, FontStyle.Normal, TextAnchor.MiddleLeft, AetherPalette.Cyan);
        body = Style(25, FontStyle.Normal, TextAnchor.MiddleLeft, AetherPalette.White);
        body.wordWrap = true;
        small = Style(18, FontStyle.Normal, TextAnchor.MiddleLeft, AetherPalette.Alpha(AetherPalette.White, 0.7f));
        button = Style(25, FontStyle.Normal, TextAnchor.MiddleLeft, AetherPalette.White);
        button.hover.textColor = AetherPalette.Cyan;
        button.active.textColor = AetherPalette.Gold;
        button.focused.textColor = AetherPalette.Cyan;
        rank = Style(210, FontStyle.Bold, TextAnchor.MiddleCenter, AetherPalette.Gold);
    }
    private static GUIStyle Style(int size, FontStyle weight, TextAnchor anchor, Color color)
    {
        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = size, fontStyle = weight, alignment = anchor, richText = false };
        style.normal.textColor = color;
        return style;
    }
    private static void Block(Rect r, Color color)
    {
        Color before = GUI.color; GUI.color = color; GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = before;
    }
    private void Option(int index, string text, float x, float y, float width = 420f)
    {
        Rect rect = new Rect(x, y, width, 62f);
        if (Event.current.type == EventType.MouseMove && rect.Contains(Event.current.mousePosition)) selected = index;
        bool active = selected == index;
        Block(rect, AetherPalette.Alpha(AetherPalette.Steel, active ? 0.94f : 0.48f));
        Block(new Rect(x, y, active ? 4f : 2f, 62f), AetherPalette.Alpha(AetherPalette.Cyan, active ? 1f : 0.35f));
        Block(new Rect(x + 18f, y + 30f, 8f, 2f), active ? AetherPalette.Cyan : AetherPalette.Alpha(AetherPalette.White, 0.35f));
        if (GUI.Button(new Rect(x + 45f, y, width - 45f, 62f), text, button)) Activate(index);
    }
    private void OnGUI()
    {
        if (state == ScreenState.Playing) return;
        Styles();
        if (state == ScreenState.Main && menuBackground != null)
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), menuBackground, ScaleMode.ScaleAndCrop);
        else Block(new Rect(0, 0, Screen.width, Screen.height), new Color(0.015f, 0.035f, 0.06f, 0.91f));
        Matrix4x4 old = GUI.matrix;
        float scale = Mathf.Min(Screen.width / 1920f, Screen.height / 1080f);
        Vector3 offset = new Vector3((Screen.width - 1920f * scale) * 0.5f, (Screen.height - 1080f * scale) * 0.5f, 0f);
        GUI.matrix = Matrix4x4.TRS(offset, Quaternion.identity, new Vector3(scale, scale, 1f));
        if (state == ScreenState.Main) DrawMain();
        else if (state == ScreenState.Victory) DrawVictory();
        else DrawPanel();
        GUI.matrix = old;
    }
    private void Brand(float x, float y)
    {
        float reveal = Mathf.Clamp01((Time.unscaledTime - enteredAt) / 0.35f);
        Block(new Rect(x, y + 14f, 8f, 70f), AetherPalette.Cyan);
        Block(new Rect(x + 18f, y + 15f, 58f, 4f), AetherPalette.Cyan);
        GUI.Label(new Rect(x + 24f, y, 480f, 100f), "BipRPG", title);
        Block(new Rect(x + 26f, y + 91f, 310f * reveal, 2f), AetherPalette.Cyan);
        GUI.Label(new Rect(x + 26f, y + 103f, 470f, 40f), "A ASCENSÃO DA LUZ", subtitle);
    }
    private void DrawMain()
    {
        if (menuStage != null && menuStage.Texture != null)
            GUI.DrawTexture(new Rect(995f, 70f, 800f, 940f), menuStage.Texture, ScaleMode.ScaleToFit);
        Brand(132f, 120f);
        GUI.Label(new Rect(158f, 300f, 450f, 38f), "CAPÍTULO I  /  A JORNADA COMEÇA", small);
        Option(0, "JOGAR", 154f, 365f); Option(1, "CONTROLES", 154f, 443f);
        Option(2, "CONFIGURAÇÕES", 154f, 521f); Option(3, "SAIR", 154f, 599f);
        GUI.Label(new Rect(158f, 955f, 550f, 42f), "LUZ  •  TECNOLOGIA  •  AVENTURA", small);
    }
    private void DrawPanel()
    {
        Block(new Rect(145f, 105f, 760f, 850f), AetherPalette.Alpha(AetherPalette.Void, 0.92f));
        Block(new Rect(145f, 105f, 4f, 850f), state == ScreenState.Defeat ? AetherPalette.Ruby : AetherPalette.Cyan);
        Brand(188f, 125f);
        float x = 214f, y = 340f;
        if (state == ScreenState.Pause)
        {
            GUI.Label(new Rect(x, y-55f, 540f, 50f), "PAUSA", subtitle);
            Option(0,"CONTINUAR",x,y); Option(1,"CONTROLES",x,y+75); Option(2,"CONFIGURAÇÕES",x,y+150); Option(3,"REINICIAR CAPÍTULO",x,y+225); Option(4,"MENU PRINCIPAL",x,y+300);
        }
        else if (state == ScreenState.Controls)
        {
            GUI.Label(new Rect(x,y-45f,540f,50f),"CONTROLES",subtitle);
            ControlGroup(x, y + 20f, "MOVIMENTAÇÃO", "WASD", "Andar", "SHIFT", "Correr", "ESPAÇO", "Pular");
            ControlGroup(x + 305f, y + 20f, "CÂMERA", "MOUSE", "Olhar", "RMB", "Mirar", "", "");
            ControlGroup(x, y + 180f, "COMBATE", "LMB", "LightPulse", "F", "Corpo a corpo", "", "");
            ControlGroup(x + 305f, y + 180f, "HABILIDADES", "Q", "LightBeam", "C", "Dash", "", "");
            ControlGroup(x, y + 320f, "INTERAÇÃO", "E", "Conversar", "", "", "", "");
            ControlGroup(x + 305f, y + 320f, "SISTEMA", "ESC", "Pausar / voltar", "", "", "", "");
            Option(0,"VOLTAR",x,y+465f);
        }
        else if (state == ScreenState.Settings)
        {
            GUI.Label(new Rect(x,y-45f,540f,50f),"CONFIGURAÇÕES",subtitle);
            GUI.Label(new Rect(x,y,550f,45f),$"SENSIBILIDADE DA CÂMERA   {(cameraController != null ? cameraController.sensitivity : 0f):F2}",body);
            if (cameraController != null) cameraController.sensitivity = GUI.HorizontalSlider(new Rect(x,y+55f,460f,30f),cameraController.sensitivity,0.02f,0.4f);
            GUI.Label(new Rect(x,y+110f,550f,45f),$"VOLUME GERAL   {AudioListener.volume:P0}",body);
            float volume = GUI.HorizontalSlider(new Rect(x,y+165f,460f,30f),AudioListener.volume,0f,1f);
            if (!Mathf.Approximately(volume, AudioListener.volume)) AetherSoundscape.SaveVolume(volume);
            Option(2,Screen.fullScreen ? "TELA CHEIA  •  ATIVA" : "TELA CHEIA  •  DESATIVADA",x,y+225f);
            Option(3,"VOLTAR",x,y+305f);
        }
        else if (state == ScreenState.Defeat)
        {
            GUI.Label(new Rect(x,y-30f,620f,60f),"BIP FICOU SEM ENERGIA",body);
            Option(0,"TENTAR NOVAMENTE",x,y+65f); Option(1,"MENU PRINCIPAL",x,y+145f);
        }
    }
    private void ControlGroup(float x, float y, string heading, string k1, string v1, string k2, string v2, string k3, string v3)
    {
        GUI.Label(new Rect(x, y, 285f, 25f), heading, small);
        Block(new Rect(x, y + 27f, 260f, 1f), AetherPalette.Alpha(AetherPalette.Cyan, 0.5f));
        ControlRow(x, y + 34f, k1, v1);
        ControlRow(x, y + 70f, k2, v2);
        ControlRow(x, y + 106f, k3, v3);
    }
    private void ControlRow(float x, float y, string key, string description)
    {
        if (string.IsNullOrEmpty(key)) return;
        Block(new Rect(x, y, 100f, 28f), AetherPalette.Alpha(AetherPalette.Steel, 0.95f));
        Block(new Rect(x, y, 3f, 28f), AetherPalette.Cyan);
        GUI.Label(new Rect(x + 9f, y, 88f, 28f), key, small);
        GUI.Label(new Rect(x + 110f, y, 170f, 28f), description, small);
    }
    private void DrawVictory()
    {
        ChapterStatistics stats = ChapterStatistics.Instance;
        float elapsed = Time.unscaledTime - enteredAt;
        Block(new Rect(110f,115f,1700f,850f),AetherPalette.Alpha(AetherPalette.Steel,0.8f));
        Block(new Rect(110f,115f,1700f,4f),AetherPalette.Gold);
        GUI.Label(new Rect(160f,145f,1000f,100f),"CAPÍTULO CONCLUÍDO",title);
        GUI.Label(new Rect(165f,250f,900f,40f),"BIPRPG   /   A ASCENSÃO DA LUZ",subtitle);
        if (stats != null && stats.Finished)
        {
            string value = stats.Rank;
            rank.normal.textColor = value.StartsWith("S") ? AetherPalette.Gold : value.StartsWith("A") ? AetherPalette.Cyan : value.StartsWith("B") ? new Color(0.75f, 0.82f, 0.87f) : value.StartsWith("C") ? new Color(0.75f, 0.46f, 0.25f) : new Color(0.55f, 0.59f, 0.62f);
            if (elapsed >= 0.65f)
            {
                RankEmblem(new Vector2(1390f,425f),rank.normal.textColor);
                GUI.Label(new Rect(1210f,290f,360f,270f),value.Substring(0,1),rank);
                GUI.Label(new Rect(1190f,580f,460f,55f),value,body);
            }
            if (elapsed >= 0.2f) GUI.Label(new Rect(170f,350f,900f,260f),
                $"SENTINELAS DA PROVAÇÃO     {stats.RequiredDefeated}/6\nSENTINELAS INVOCADAS          {stats.SummonedDefeated}\nIMPERADOR RUBRO                 {(QuestFlags.BossDefeated ? "DERROTADO" : "—")}\nTEMPO                                          {Mathf.FloorToInt(stats.TimeElapsed / 60f):00}:{Mathf.FloorToInt(stats.TimeElapsed % 60f):00}\nDANO RECEBIDO                          {stats.DamageReceived}\nPONTUAÇÃO                                  {stats.Score:N0}",body);
            string precision = "PULSE  " + (stats.PulsesFired > 0 ? stats.PulseAccuracy.ToString("P0") : "—") + "     BEAM  " + (stats.BeamDuration > 0 ? stats.BeamAccuracy.ToString("P0") : "—");
            GUI.Label(new Rect(170f,635f,900f,50f),precision,small);
            GUI.Label(new Rect(170f,685f,900f,45f),$"MORTES  {ChapterStatistics.SessionDeaths}    REINÍCIOS  {ChapterStatistics.SessionRestarts}",small);
        }
        else GUI.Label(new Rect(170f,370f,900f,70f),"Estatísticas indisponíveis.",body);
        Option(0,"JOGAR NOVAMENTE",170f,790f); Option(1,"MENU PRINCIPAL",620f,790f);
    }
    private static void RankEmblem(Vector2 center, Color color)
    {
        Matrix4x4 previous = GUI.matrix;
        GUIUtility.RotateAroundPivot(45f, center);
        float half = 153f;
        Block(new Rect(center.x-half+10f,center.y-half+10f,half*2f-20f,half*2f-20f),AetherPalette.Alpha(AetherPalette.Void,0.65f));
        Block(new Rect(center.x-half,center.y-half,half*2f,4f),color);
        Block(new Rect(center.x-half,center.y+half-4f,half*2f,4f),color);
        Block(new Rect(center.x-half,center.y-half,4f,half*2f),color);
        Block(new Rect(center.x+half-4f,center.y-half,4f,half*2f),color);
        float inner = half - 18f;
        Block(new Rect(center.x-inner,center.y-inner,inner*2f,2f),AetherPalette.Alpha(color,0.45f));
        Block(new Rect(center.x-inner,center.y+inner-2f,inner*2f,2f),AetherPalette.Alpha(color,0.45f));
        Block(new Rect(center.x-inner,center.y-inner,2f,inner*2f),AetherPalette.Alpha(color,0.45f));
        Block(new Rect(center.x+inner-2f,center.y-inner,2f,inner*2f),AetherPalette.Alpha(color,0.45f));
        GUI.matrix = previous;
    }
    private void OnDestroy() { BlocksGameplay = false; Time.timeScale = 1f; }
}
