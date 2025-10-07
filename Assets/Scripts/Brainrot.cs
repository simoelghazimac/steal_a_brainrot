using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Brainrot : MonoBehaviour
{
    public enum BrainrotType
    {
        Ordinary,
        Gold,
        Diamond,
        Rainbow
    }
    [Header("           Character Type")]
    public BrainrotType brainrotType;

    [Header("           Stats")]
    public bool showDummyValue;
    public string dummyPrice, dummyMoneyGenerationValue;
    public Transform infoTransform;
    public string characterName;
    public long priceValue, moneyGenerationValue;

    [Header("           Text Fields")]
    public TextMeshPro nameText;
    public TextMeshPro priceText, moneyGenerationText, generatedMoneyText;


    [Header("           Movement")]
    public float moveSpeed = 2f;
    public Transform pointA;
    private Transform pointB;
    public string pointBName;
    public Transform pointC; // assign in Inspector for bought destination
    Vector3 originalPosition;

    [Header("           Misc. References")]

    public GameObject triggerCollider, moneyGeneratedCollider;
    public GameObject particle;
    private Transform currentTarget;
    private Animator animator;
    private int frameCounter = 0;
    private Camera targetCamera;

    public bool isBought = false;   // flag for purchase
    private bool reachedPointC = false;
    public bool isGeneratingMoney = false;

    public long generatedMoney = 0;

    public int spotNumber = -1;
    public bool isLast;

    [Header("           AI References")]

    public bool isAI;
    public bool isStolen;
    [Header("           AI Stealing Related")]
    public bool isStolenbyAI;             //yo
    public bool sold;                     //yo
    public bool PlayerTookBack;          //yo
    public bool inmyhouse;

    [Header("           Health Related")]
    public float maxHealth = 500f;
    public float currentHealth;
    public Image healthFillImage;
    private void Start()
    {
        //    moveSpeed = 30;

        if (brainrotType == BrainrotType.Gold)
        {
            moneyGenerationValue = (long)(moneyGenerationValue * 1.25f);
        }
        if (transform.childCount > 0)
            SetStat();
        else
        {
            Destroy(gameObject);
        }

        SetPoints();
        SetCamera();
        if (particle)
        {
            particle.SetActive(true);
        }
        Invoke("SaveStateMethod", 1.0f);
        if (isAI)
        {
            Invoke("PlacedPurchasedCharacter", 2.0f);
        }

        if(healthFillImage==null)
        {
            foreach (Transform child in transform)
            {
                if (child.name == "HealthImage")
                {
                    healthFillImage = child.gameObject.GetComponent<Image>();
                    break; // stop once found
                }
            }
        }


        currentHealth = maxHealth;
        UpdateHealthBar();
        BrainrotManager.instance?.RegisterBrainrot(transform); // register with manager
    }

    void PlacedPurchasedCharacter()
    {
        if (PlayerPrefs.GetInt(characterName) == 1 && PlayerPrefs.GetInt("Placed") == 0)
        {
            gameObject.SetActive(true);
            PlaceToAvailablePlace();
            EnableTriggerCollider(false);
            StartCoroutine(GenerateMoneyRoutine());
            PlayerPrefs.SetInt("Placed", 1);
        }
    }
    void SaveStateMethod()
    {
        if (isBought || isStolen)
        {
            EnableTriggerCollider(false);
            StartCoroutine(GenerateMoneyRoutine());
        }
    }

    private void Update()
    {
        if (frameCounter % 2 == 0)
        {
            #region for Not AI Brainrots
            if (!isAI)
            {
                if (!isBought)
                {
                    MoveBetweenPoints(); // looping A  B
                }
                else if (!reachedPointC)
                {
                    MoveToPointC(); // after purchase
                }
            }
            else
            {
                if (animator)
                    animator.SetBool("IsMove", false);
            }
            if(generatedMoneyText)
                generatedMoneyText.text = "$" + generatedMoney.ToString();
            #endregion
        }
        frameCounter++;
        if (frameCounter % 10 == 0 && targetCamera)
        {
            infoTransform.LookAt(targetCamera.transform);
        }
    }
    public void PlaceToAvailablePlace()
    {
        if (isAI)
        {
            MyHouse.instance.TryReserveFirstFreePlace(out spotNumber, out pointC);
            transform.position = pointC.position;
            reachedPointC = true;

            if (animator)
                animator.SetBool("IsMove", false); // stop animation

            moneyGeneratedCollider.SetActive(true);
            StartGeneratingMoney();
            AIStealingManager.instance.RefreshHouseObjectList();   //yo
        }
    }
    public void SetStat()
    {
        animator = GetComponent<Animator>();
        nameText.text = characterName;
        priceText.text = "Price: " + FormatNumber(priceValue) + "$";
        moneyGenerationText.text = FormatNumber(moneyGenerationValue) + "$/sec";

        if (showDummyValue)
        {
            priceText.text = dummyPrice;
            moneyGenerationText.text = dummyMoneyGenerationValue;
        }
    }
    string FormatNumber(long value)
    {
        if (value >= 1_000_000_000_000) // Trillions
            return (value / 1_000_000_000_000f).ToString("0.0") + " Trillion";
        else if (value >= 1_000_000_000) // Billions
            return (value / 1_000_000_000f).ToString("0.0") + " Billion";
        else if (value >= 1_000_000) // Millions
            return (value / 1_000_000f).ToString("0.0") + " Million";
        else if (value >= 1_000) // Thousands
            return (value / 1_000f).ToString("0.0") + "k";
        else
            return value.ToString();
    }

    void SetPoints()
    {
        if(pointA==null)
        {
            pointA = GameObject.Find("pointA").transform;
        }
        originalPosition = transform.position;
        pointB = GameObject.Find(pointBName).transform;
        currentTarget = pointB;
    }

    void SetCamera()
    {
        targetCamera = Camera.main;
    }

    void MoveBetweenPoints()
    {
        if (isGeneratingMoney)
            return;
        if (pointB == null) return;

        if (animator)
            animator.SetBool("IsMove", true);

        // Move towards pointB
        transform.position = Vector3.MoveTowards(
            transform.position,
            currentTarget.position,
            moveSpeed * Time.deltaTime
        );

        // If reached pointB, teleport back to original position
        if (Vector3.Distance(transform.position, pointB.position) < 0.05f)
        {
            transform.position = pointA.position;
        }
    }

    void TempMethod()
    {
        PlayerPrefs.SetInt("LastReached", 0);
    }
    void MoveToPointC()
    {
        if (pointC == null) return;

        if (animator)
            animator.SetBool("IsMove", true);

        transform.position = Vector3.MoveTowards(
            transform.position,
            pointC.position,
            (moveSpeed * 2) * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, pointC.position) < 0.05f)
        {
            transform.position = pointC.position;
            reachedPointC = true;

            if (animator)
                animator.SetBool("IsMove", false); // stop animation

            StartGeneratingMoney();
        }
        else
        {
            transform.LookAt(pointC.position);
        }
    }

    public void BuyCharacter()
    {
        // Try to reserve a spot and set pointC to that spot immediately
        if (MyHouse.instance != null &&
            MyHouse.instance.TryReserveFirstFreePlace(out spotNumber, out pointC))
        {
            isBought = true;            // will start moving to pointC in Update
            reachedPointC = false;

            if (particle) particle.SetActive(false);
        }
    }
    public void SellCharacter()
    {
        // stop money generation and free the reserved spot
        isGeneratingMoney = false;

        if (MyHouse.instance != null)
            MyHouse.instance.ReleasePlace(spotNumber);

        spotNumber = -1;
        reachedPointC = false;
        AIStealingManager.instance.RefreshHouseObjectList();  //yo
    }

    public void EnableTriggerCollider(bool status)
    {
        triggerCollider.SetActive(status);
        moneyGeneratedCollider.SetActive(!status);
    }
    void StartGeneratingMoney()
    {
        if (GetComponent<BuyThisCharacter>() || isStolen)
        {
            transform.localEulerAngles = pointC.eulerAngles;
        }
        else
        {
            transform.localEulerAngles = pointC.localEulerAngles;
        }
        if (!isGeneratingMoney) // prevent multiple coroutines
        {
            isGeneratingMoney = true;
            StartCoroutine(GenerateMoneyRoutine());
        }
        inmyhouse = true; //yo
    }
    IEnumerator GenerateMoneyRoutine()
    {
        while (isGeneratingMoney)
        {
            generatedMoney = generatedMoney + moneyGenerationValue;
            PriceManager.instance.generatedMoneyToCollect = generatedMoney;
            // wait 1 second before next generation
            yield return new WaitForSeconds(1f);
        }
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;

        UpdateHealthBar();
        if (currentHealth <= 0f)
        {
            Die();
        }
    }
    void UpdateHealthBar()
    {
        if (healthFillImage)
        {
            float normalized = (float)currentHealth / maxHealth;
            healthFillImage.fillAmount = normalized;

            // Optional: Hide bar at full health
            // healthFillImage.transform.parent.gameObject.SetActive(normalized < 1f);
        }
    }

    void Die()
    {
        BrainrotManager.instance?.UnregisterBrainrot(transform);
        // AIStealingManager.instance.RefreshHouseObjectList(); // update available objects
        //Destroy(gameObject);
        UIManager.instance.BrainrotOwned(GetComponent<Brainrot>());
    }
    void OnDisable()
    {
        if (BrainrotManager.instance != null)
            BrainrotManager.instance.UnregisterBrainrot(transform);
    }
}
