using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Configurações")]
    [Tooltip("Nome ou índice da cena do jogo para carregar")]
    public string sceneToLoad = "GameScene";

    // Função para iniciar o jogo carregando uma cena
    public void StartGame()
    {
        Debug.Log("Carregando a cena: " + sceneToLoad);
        SceneManager.LoadScene(sceneToLoad);
    }

    // Função para carregar uma cena pelo índice (útil se você preferir não usar string)
    public void StartGameByIndex(int sceneIndex)
    {
        Debug.Log("Carregando cena de índice: " + sceneIndex);
        SceneManager.LoadScene(sceneIndex);
    }

    // Função para aplicar no botão de Sair/Quit e fechar o game
    public void QuitGame()
    {
        Debug.Log("Fechando o jogo...");
        Application.Quit();
        
        // Esta linha permite que o "Quit" também pare de rodar no Editor da Unity, para facilitar os testes.
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
