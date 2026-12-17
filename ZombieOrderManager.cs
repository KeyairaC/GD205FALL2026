  
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.InputSystem;

public class ZombieOrderManager : MonoBehaviour
{
    public enum FoodType
    {
        Pizza,
        IceCream,
        Burger,
        Coffee
    }

    [Header("Zombie Settings")]
    public GameObject zombiePrefab;
    public Transform spawnPoint;
    public Transform counterPoint;

    [Header("Audio Settings")]
    public AudioSource soundEffectSource;
    public AudioClip dinerBellSound;
    public AudioClip zombieDyingSound;
    public AudioClip zombieHitSound;
    public AudioClip zombieGrowlSound;

    public AudioClip victorySound;
    public AudioClip failureSound;

    public float walkSpeed = 1.5f;
    public float arrivalDistance = 0.15f;
    public float zombieScale = 3.15f;

    private GameObject currentZombie;
    private bool walkingToCounter = false;

    private Animator zombieAnimator;
    public RuntimeAnimatorController zombieController;

    [Header("Customer Mood")]

    public Renderer[] moodLights;

    public float greenDuration = 12f;
    public float orangeDuration = 8f;
    public float redGameOverDuration = 5f; 

    private float patienceTimer = 0f;
    private bool patienceActive = false;
    private bool gameOver = false;

    private int currentMoodStage = -1;

    private MaterialPropertyBlock moodBlock;

    private static readonly int EmissionColorID = Shader.PropertyToID("_EmissionColor");

    [Header("Order Display")]
    public TMP_Text orderText;
    public TMP_Text feedbackText;
    public Image orderImage;
    

    [Header("Food Images")]
    public Sprite pizzaSprite;
    public Sprite iceCreamSprite;
    public Sprite burgerSprite;
    public Sprite coffeeSprite;

    private FoodType currentOrder;
    private bool acceptingOrder = false;

    [Header("Game Progression")]

    public int customersToWin = 20;
    private int customersServed = 0;
    private bool gameWon = false;

    void Start()
    {
        // Hide the order until the zombie reaches the counter
        orderText.text = "";
        feedbackText.text = "";
        orderImage.enabled = false;

        SpawnZombie();
    }

    void Update()
    {
        // Restart the game
    if ((gameOver || gameWon) &&
        Keyboard.current != null &&
        Keyboard.current.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    
       if (patienceActive && !gameOver && !gameWon)
        {
            
            UpdateCustomerMood();
            UpdateMoodLights();
        }

// Only move if a zombie is moving
    if (!gameWon && !gameOver &&
        walkingToCounter && currentZombie != null)
        {
            WalkToCounter();
        }
    }

    void UpdateCustomerMood()
    {
        patienceTimer += Time.deltaTime;

        float currentGreen = GetCurrentGreenDuration();
        float currentOrange = GetCurrentOrangeDuration();

        float orangeStart = currentGreen;
        float redStart = currentGreen + currentOrange;

        if (patienceTimer < orangeStart)
        {
            SetMoodStage(0);
        }
        else if (patienceTimer < redStart)
        {
            SetMoodStage(1);
        }
        else
        {
            SetMoodStage(2);
            
            float timeInRed = patienceTimer - redStart;

            if (timeInRed >= redGameOverDuration)
            {
                TriggerGameOver();
            }
        }
    }

void SetMoodStage(int stage)
    {
        currentMoodStage = stage;
    }
    float GetCurrentGreenDuration()
    {
        return Mathf.Max(3f, greenDuration - customersServed * 0.45f);
    }

    float GetCurrentOrangeDuration()
    {
        return Mathf.Max(2f, orangeDuration - customersServed * 0.3f);
    }

    void UpdateMoodLights()
    {

   float currentGreen = GetCurrentGreenDuration();
   float currentOrange = GetCurrentOrangeDuration();

   float orangeStart = currentGreen;
   float redStart = currentGreen + currentOrange;

    Color moodColor;

    // Gradually turns to green
    if (patienceTimer < orangeStart)
        {
          float progress = patienceTimer / currentGreen;  

          moodColor = Color.Lerp(Color.green, new Color(1f, 0.4f, 0f), progress);
        }

        // Orange changes to red
        else if (patienceTimer < redStart)
        {
            float progress =
            (patienceTimer - orangeStart) / currentOrange;

            moodColor = Color.Lerp(new Color(1f, 0.4f, 0f), Color.red, progress);
        }
        else
        {
            moodColor = Color.red;
        }
        
        moodColor *= 2f;

        if (moodBlock == null)
            moodBlock = new MaterialPropertyBlock();

            foreach (Renderer moodLight in moodLights)
        {
            if (moodLight == null)
                continue;

                moodLight.GetPropertyBlock(moodBlock);

                moodBlock.SetColor(EmissionColorID, moodColor);

                moodLight.SetPropertyBlock(moodBlock);
        }
    }
        
        
   
    void TriggerGameOver()
    {

    gameOver = true;
    soundEffectSource.PlayOneShot(failureSound, 2f);
    patienceActive = false;
    acceptingOrder = false;
    walkingToCounter = false;

    feedbackText.text = "Game over! Customer left in frustation!";

    Debug.Log("Game Over! Customer patience expired!");
    }

    void TriggerWin()
{
    gameWon = true;

    soundEffectSource.PlayOneShot(victorySound);

    patienceActive = false;
    acceptingOrder = false;
    walkingToCounter = false;

    feedbackText.text =
        "Awesome! You served 20 zombies!\nPress R to play again!";

    orderText.text = "RESTAURANT SUCCESS!";

    Debug.Log("YOU' WIN! All 20 zombies were served!");
}

    void SpawnZombie()
    {
        // Spawn zombie at the door
        currentZombie = Instantiate(
            zombiePrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );
//ring ring
        if (soundEffectSource != null && dinerBellSound != null)
{
    soundEffectSource.PlayOneShot(dinerBellSound);
}
         //Reset the customers patience
         patienceTimer = 0f;
         patienceActive = true;
         gameOver = false;
         currentMoodStage = -1;

        // Start with happy mood
        SetMoodStage(0);

        // This is what detects the animator component
        zombieAnimator = currentZombie.GetComponentInChildren<Animator>();
        // This starts the walking animation when the zombie is spawned   
        if (zombieAnimator != null)
        {

            zombieAnimator.runtimeAnimatorController = zombieController;
            zombieAnimator.SetBool("IsWalking", true);
        
            Debug.Log("Animator found on: " + zombieAnimator.gameObject.name);
            Debug.Log("IsWalking value: " + zombieAnimator.GetBool("IsWalking"));
        }
        else
        {
            Debug.LogError("NO ANIMATOR FOUND ON SPAWNED ZOMBIE!");
        }
        currentZombie.transform.localScale =
    Vector3.one * zombieScale;

        // Start walking toward the counter
        walkingToCounter = true;

        // Prevent orders while the zombie is walking
        acceptingOrder = false;

        orderText.text = "";
        orderImage.enabled = false;

        feedbackText.text = "Customer approaching...";
    }

    
    void WalkToCounter()
    {
        // Calculate direction toward the counter
        Vector3 direction =
            counterPoint.position - currentZombie.transform.position;

        // Check whether the zombie has arrived
        if (direction.magnitude <= arrivalDistance)
        {
            walkingToCounter = false;

            if (zombieAnimator != null)
            {
                zombieAnimator.SetBool("IsWalking", false);
            }

        soundEffectSource.PlayOneShot(zombieHitSound);
            // Generate the order only after arrival
            ShowOrder();

            return;
        }

        // Face the direction of movement
        Vector3 flatDirection =
            new Vector3(direction.x, 0f, direction.z);

        if (flatDirection.sqrMagnitude > 0.001f)
        {
            currentZombie.transform.rotation =
                Quaternion.LookRotation(flatDirection);
        }

        // Move the zombie toward the counter
        currentZombie.transform.position =
            Vector3.MoveTowards(
                currentZombie.transform.position,
                counterPoint.position,
                walkSpeed * Time.deltaTime
            );
    }

    void ShowOrder()
    {
        // Generate a random food order
        currentOrder = (FoodType)Random.Range(0, 4);

        orderText.text = "Zombie wants: " + currentOrder;

        switch (currentOrder)
        {
            case FoodType.Pizza:
                orderImage.sprite = pizzaSprite;
                break;

            case FoodType.IceCream:
                orderImage.sprite = iceCreamSprite;
                break;

            case FoodType.Burger:
                orderImage.sprite = burgerSprite;
                break;

            case FoodType.Coffee:
                orderImage.sprite = coffeeSprite;
                break;
        }

        orderImage.enabled = true;

        feedbackText.text = "Objective: Select the correct food!";


        // Player can now fulfill the order
        acceptingOrder = true;
    }

    public void ChooseFood(FoodType selectedFood)
    {
        if (!acceptingOrder || gameOver || gameWon)
    {
    return;
    }
        if (selectedFood == currentOrder)
{
    soundEffectSource.PlayOneShot(zombieGrowlSound);
    acceptingOrder = false;
    patienceActive = false;

    customersServed++;

    feedbackText.text =
        "Correct order! Customers served: " +
        customersServed + " / " + customersToWin;

    // Check if the player has won
    if (customersServed >= customersToWin)
    {
        TriggerWin();
        return;
    }

    StartCoroutine(NextZombie());
} 
        else
        {
            soundEffectSource.PlayOneShot(zombieDyingSound);
            feedbackText.text = "Wrong order! Try again!";
        }
    }

    IEnumerator NextZombie()
    {
        yield return new WaitForSeconds(1.5f);

        Destroy(currentZombie);

        currentZombie = null;

        orderText.text = "";
        orderImage.enabled = false;
        feedbackText.text = "";

        yield return new WaitForSeconds(1f);

        SpawnZombie();
    }
}
