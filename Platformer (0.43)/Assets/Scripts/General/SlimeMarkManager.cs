using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class SlimeMarkManager : GameWorldPart
{
    public static SlimeMarkManager instance;
    [SerializeField] SpriteRenderer markPrefab;
    [SerializeField] Sprite[] markDefaultSprites;
    [SerializeField] Sprite[] markFireSprites;
    [SerializeField] Sprite[] markElectricitySprites;
    [SerializeField] Sprite[] markFrostSprites;
    [SerializeField] SpriteRenderer[] markInstances;
    [SerializeField] int maxTotalMarks;
    int currentMarkIndex;

    void Awake()
    {
        instance = this;
        markInstances = new SpriteRenderer[maxTotalMarks];
    }

    void Update()
    {
        
    }

    public void AddMark(Vector2 markPos, Element element)
    {
        Debug.Log("Mark spawned!");
        SpriteRenderer newMark = Instantiate(markPrefab, position: markPos, rotation: Quaternion.identity); //parent:GameManager.instance.GetCurrentRoom()
        switch (element)
        {
            case Element.None:
                newMark.sprite = markDefaultSprites[Random.Range(0, markDefaultSprites.Length)];
                break;
            case Element.Fire:
                newMark.sprite = markFireSprites[Random.Range(0, markFireSprites.Length)];
                break;
            case Element.Electricity:
                newMark.sprite = markElectricitySprites[Random.Range(0, markElectricitySprites.Length)];
                break;
            case Element.Frost:
                newMark.sprite = markFrostSprites[Random.Range(0, markFrostSprites.Length)];
                break;
        }
        newMark.flipX = Random.Range(0, 2) == 1;
        
        //markInstances[currentMarkIndex] = newMark;
        //currentMarkIndex++;

        //--> I think Aleksander changed something, and now Marks don't spawn at all :\ 
    }

    public void ClearAll()
    {
        foreach (SpriteRenderer mark in markInstances)
        {
            Destroy(mark);
        }
    }

    public override void Prepare()
    {
        
    }

    public override void Activate()
    {
        
    }

    public override void Deactivate()
    {
        
    }

    public override void Reset()
    {
        ClearAll();
        currentMarkIndex = 0;
    }
}
