using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuManager : MonoBehaviour
{
    [Header("Configurações do Pause")]
    [Tooltip("Arraste aqui o GameObject (Painel UI) que você quer mostrar quando o jogo estiver pausado")]
    public GameObject painelDePause;

    [Tooltip("Nome da cena do Menu Inicial para quando o jogador quiser sair")]
    public string nomeCenaMenuInicial = "MainMenuScene";

    // Variável interna para saber se o jogo está pausado ou não
    private bool jogoPausado = false;

    void Start()
    {
        // Garante que o jogo comece no tempo normal e o menu de pause oculto
        if (painelDePause != null)
        {
            painelDePause.SetActive(false);
        }
        Time.timeScale = 1f;
        jogoPausado = false;
    }

    void Update()
    {
        // Verifica se o botão 'Esc' do teclado foi pressionado
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            AlternarPause();
        }
    }

    // Função que você pode chamar manualmente em botões na tela ou usando a tecla Esc.
    // Ela vai pausar se não estiver pausado e despausar se estiver.
    public void AlternarPause()
    {
        if (jogoPausado)
        {
            ContinuarJogo();
        }
        else
        {
            PausarJogo();
        }
    }

    // Função para aplicar ao seu botão específico de pausar (se você tiver um botão na tela)
    public void PausarJogo()
    {
        if (painelDePause != null)
        {
            painelDePause.SetActive(true); // Exibe o painel de pause
        }
        
        Time.timeScale = 0f; // Congela o tempo do jogo
        jogoPausado = true;
    }

    // Função para aplicar ao seu botão de "Continuar/Voltar" do menu de pause
    public void ContinuarJogo()
    {
        if (painelDePause != null)
        {
            painelDePause.SetActive(false); // Esconde o painel de pause
        }
        
        Time.timeScale = 1f; // Volta o tempo do jogo ao normal
        jogoPausado = false;
    }

    // Função para aplicar no botão que te leva de volta pro Menu Inicial
    public void VoltarMenuInicial()
    {
        // É CRÍTICO restaurar o tempo do jogo antes de carregar o menu, 
        // senão o menu iniciará com o tempo congelado também.
        Time.timeScale = 1f; 
        jogoPausado = false;
        
        SceneManager.LoadScene(nomeCenaMenuInicial);
    }
}
