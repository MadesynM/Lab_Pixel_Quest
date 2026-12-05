
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class CharacterManager : MonoBehaviour
{
    public static CharacterManager Instance { get; private set; }

    [Header("Character Sprites")]
    [SerializeField] private List<Sprite> characterSprites = new List<Sprite>();

    public int selectedCharacterIndex;

    private const string CHARACTER_KEY = "SelectedCharacter";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadCharacter();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    // Called by UI buttons
    public void SelectCharacter(int index)
    {
        if (index < 0 || index >= characterSprites.Count)
            return;

        selectedCharacterIndex = index;

        PlayerPrefs.SetInt(CHARACTER_KEY, index);
        PlayerPrefs.Save();

        SceneManager.LoadScene("Tutorial");
    }

    // Load saved character
    private void LoadCharacter()
    {
        if(GameObject.Find("Player") != null)
        {
            UpdatePlayerSprite();
        }
        selectedCharacterIndex = PlayerPrefs.GetInt(CHARACTER_KEY, 0);

        if (selectedCharacterIndex < 0 ||
            selectedCharacterIndex >= characterSprites.Count)
        {
            selectedCharacterIndex = 0;
        }
    }

    // Called whenever a new scene loads
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdatePlayerSprite();
    }

    private void UpdatePlayerSprite()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player == null)
            return;

        SpriteRenderer spriteRenderer = player.GetComponent<SpriteRenderer>();

        if (spriteRenderer == null)
            return;

        spriteRenderer.sprite = characterSprites[selectedCharacterIndex];

    }
    public void SelectCharacter0()
    {
        SelectCharacter(0);
    }

    public void SelectCharacter1()
    {
        SelectCharacter(1);
    }

    public void SelectCharacter2()
    {
        SelectCharacter(2);
    }

    public void SelectCharacter3()
    {
        SelectCharacter(3);
    }

}
