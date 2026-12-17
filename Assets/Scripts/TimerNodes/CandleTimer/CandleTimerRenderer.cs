using UnityEngine;
using System.Collections;
using UnityEngine.Events;
using System.Collections.Generic;
using TMPro;
public class CandleRenderer : MonoBehaviour
{
   

    [SerializeField] private ITimerNode candleTimer;

    [Header("Start and complete node material Flash")]
    [SerializeField] private Material WireNodeOnMaterial;
    [SerializeField] private Material WireNodeOffMaterial;
    [SerializeField] private GameObject StartNode;
    [SerializeField] private GameObject EndNode;
    [SerializeField] private GameObject LightNode;

    [Header("Start and complete node Item Animation")]
    [SerializeField] private GameObject CandleHolder;
    [SerializeField] private GameObject CandleFlame;
    private SpriteRenderer flame;
    private Light flameLight;
    private float flickerPhase;

    [SerializeField] private float CandleMaxScale = 1.0f;
    [SerializeField] private float reduceRate = 0.1f; // Rate at which the flame reduces in size

    [SerializeField] private GameObject Spark;
    [SerializeField] private float SparkDuration = 0.5f; // Duration for which the spark is visible


    public bool isPlaying = false;
    public bool isComplete = false;

    
    
    // [SerializeField] private GameObject ItemHolder;
    // [SerializeField] private Sprite IdleImage;
    // [SerializeField] private List<Sprite> StartImage;
    // [SerializeField] private Sprite EndImage;

    [Header("Timer Value")]
    [SerializeField] private TMPro.TextMeshPro timerText;

    private void Awake()
    {
        if (candleTimer == null)
        {
            candleTimer = GetComponent<ITimerNode>();
        }
        else
        {
            Debug.LogWarning("CandleTimer component is not assigned or found on the GameObject.");
            throw new System.Exception("CandleTimer component is not assigned or found on the GameObject.");
        }

        //Register to the timer events
        candleTimer.onNew.AddListener(OnNewTimerStart);
        candleTimer.onStart.AddListener(OnTimerStart);
        candleTimer.onPause.AddListener(OnTimerPause);
        candleTimer.onComplete.AddListener(OnTimerComplete);
        // candleTimer.onReset.AddListener(OnNewTimerStart);
        SetSpeed(candleTimer.maxDuration);
        CandleHolder.SetActive(true);
        CandleFlame.SetActive(false);
        CreateFlame();
        CandleHolder.transform.localScale = Vector3.one * CandleMaxScale;
        timerText.text = Mathf.CeilToInt(candleTimer.maxDuration).ToString();
    }

    

    private void CreateFlame()
    {
        // Keep the soft particle as a halo. The silhouette needs a fixed size
        // independent of the wax, which scales down to a tenth of its height.
        flame = new GameObject("Flame core", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
        flame.transform.SetParent(transform, false);
        var texture = new Texture2D(48, 96, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < texture.height; y++)
        for (int x = 0; x < texture.width; x++)
        {
            float h = (y + .5f) / texture.height;
            float side = (x + .5f) / texture.width * 2 - 1;
            float radius = 2.6f * Mathf.Sqrt(h) * (1 - h);
            float edge = Mathf.Abs(side - .13f * h * h) / radius;
            float heat = Mathf.Clamp01(1.5f - edge - h);
            var color = Color.Lerp(new Color(1, .34f, .03f), new Color(1, .86f, .18f), heat);
            color = Color.Lerp(color, new Color(1, 1, .87f), Mathf.SmoothStep(0, 1, heat * 3 - 2));
            color.a = Mathf.Clamp01((1 - edge) * 9);
            texture.SetPixel(x, y, color);
        }
        texture.Apply(false, true);
        flame.sprite = Sprite.Create(texture, new Rect(0, 0, 48, 96), new Vector2(.5f, 0),
            96, 0, SpriteMeshType.FullRect);
        flame.enabled = false;
        flickerPhase = transform.position.x * 4;
        flameLight = LightNode.GetComponent<Light>();
        if (flameLight)
            flameLight.color = new Color(1, .56f, .19f);
    }

    private void LateUpdate()
    {
        flame.enabled = isPlaying;
        CandleFlame.SetActive(isPlaying);
        if (!isPlaying)
            return;

        float t = Time.time + flickerPhase;
        float flicker = Mathf.PerlinNoise(t * 9, .4f) - .5f;
        float lean = Mathf.PerlinNoise(t * 5, .8f) - .5f;
        flame.transform.position = CandleFlame.transform.parent.position;
        flame.transform.localRotation = Quaternion.Euler(0, 0, lean * 26);
        flame.transform.localScale = new Vector3(.85f - flicker * .25f, 1.05f + flicker * .42f, 1);
        if (flameLight)
        {
            flameLight.transform.position = flame.transform.position + Vector3.up * .26f;
            flameLight.intensity = 1.5f + flicker;
        }
    }

    private void OnDestroy()
    {
        if (flame && flame.sprite)
        {
            Destroy(flame.sprite.texture);
            Destroy(flame.sprite);
        }
    }

    public void SetSpeed(float maxTimeDuration){
            reduceRate = (CandleMaxScale- 0.1f) / maxTimeDuration;    
    }

    public void ResetCandle()
    {
        SetSpeed(candleTimer.maxDuration);
        isPlaying = false;
        CandleHolder.transform.localScale = Vector3.one * CandleMaxScale;
    }

    private void OnTimerStart()
    {
        
   
        // Handle the timer start event
        Debug.Log("Candle Timer Started");
        isPlaying = true;
        StartCoroutine(PulseMaterial(StartNode, WireNodeOnMaterial, 0.2f));
        StartCoroutine(ShowSpark());
        // ItemHolder.GetComponent<SpriteRenderer>().sprite = getStartImageForTime(candleTimer.timeElapsed);
        LightNode.SetActive(true);

    }
    // Show the spark effect when called and then stop 
    private IEnumerator ShowSpark()
    {
        if(!isComplete){
        Spark.SetActive(true);
        yield return new WaitForSeconds(SparkDuration);
        Spark.SetActive(false);}
    }
    private void OnTimerPause()
    {
        // Handle the timer pause event
        Debug.Log("Candle Timer Paused");
        isPlaying = false;
        LightNode.SetActive(false);

    }

    private void OnTimerComplete()
    {
        isPlaying = false;
        isComplete = true;
        // Handle the timer complete event
        Debug.Log("Candle Timer Completed");
        StartCoroutine(PulseMaterial(EndNode, WireNodeOnMaterial, 0.2f));
        timerText.text = Mathf.CeilToInt(candleTimer.maxDuration - candleTimer.timeElapsed).ToString();
        // ItemHolder.GetComponent<SpriteRenderer>().sprite = EndImage;
        LightNode.SetActive(false);
    }


    private void OnNewTimerStart()
    {
        Debug.Log("Candle Timer Reset" + candleTimer.maxDuration);
        CandleHolder.transform.localScale = Vector3.one * CandleMaxScale;
        SetSpeed(candleTimer.maxDuration);
        ResetCandle();
        // Handle the new timer start event
        Debug.Log("Candle Timer New Start");
        StopAllCoroutines();
        isPlaying = false;
        isComplete = false;
        // ItemHolder.GetComponent<SpriteRenderer>().sprite = IdleImage;
        timerText.text = Mathf.CeilToInt(candleTimer.maxDuration - candleTimer.timeElapsed).ToString();
        LightNode.SetActive(false);
    }

    private IEnumerator PulseMaterial(GameObject target, Material material, float duration)
    {
        Renderer renderer = target.GetComponent<Renderer>();
        if (renderer != null)
        {
            Material originalMaterial = renderer.material;
            renderer.material = material;

            yield return new WaitForSeconds(duration);

            renderer.material = originalMaterial;
        }
    }

    public void FixedUpdate()
    {
          if(candleTimer.timerState == TimerState.Running){
            timerText.text = Mathf.CeilToInt(candleTimer.maxDuration - candleTimer.timeElapsed).ToString();
        }
        
        if ( isPlaying)
        {
            // Reduce the candle flame size over time
            float newScale = CandleHolder.transform.localScale.y - reduceRate * Time.fixedDeltaTime;
            newScale = Mathf.Max(newScale, 0.1f); // Ensure the flame doesn't disappear completely
            CandleHolder.transform.localScale = new Vector3(1, newScale, 1);
        }

    }

    // private Sprite getStartImageForTime(float timeElapsed)
    // {
    //     int index = Mathf.FloorToInt((timeElapsed / candleTimer.maxDuration) * StartImage.Count);
    //     index = Mathf.Clamp(index, 0, StartImage.Count - 1);
    //     return StartImage[index];
    // }
}
