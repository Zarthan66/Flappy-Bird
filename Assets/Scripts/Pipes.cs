using TMPro;
using UnityEngine;

public class Pipes : MonoBehaviour
{
    [SerializeField, Range(0, 3)]
    public int difficultyLevel;
    private int topDiff;
    private int bottomDiff;

    [Tooltip("Vertical position of the pipes. If randomizedVerticalPos is true, this value will be ignored.")]
    public int verticalPosLvl;
    public bool randomizedVerticalPos = false;
    private GameObject scoreArea;
    private GameObject topPipe;
    private GameObject bottomPipe;
    public float speed = 5f;
    public float deathRange = -50f;
    public int scoreIncrement;
   
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        topPipe = transform.Find("TopPipe").gameObject;
        bottomPipe = transform.Find("BottomPipe").gameObject;
        scoreArea = transform.Find("ScoreArea").gameObject;

        topDiff = Random.Range(0, difficultyLevel + 1);
        bottomDiff = Random.Range(0, difficultyLevel + 1);
        Debug.Log("Top Diff: " + topDiff + ", Bottom Diff: " + bottomDiff);

        // making sure that the entrance of the pipes is not too narrow for the player to pass through
        if (topDiff == 3)
            bottomDiff--;
        else if (bottomDiff == 3)
            topDiff--;

        //Debug.Log("after Top Diff: " + topDiff + ", after Bottom Diff: " + bottomDiff);
        Vector3 localPosTopPipe = topPipe.transform.localPosition;
        Vector3 localPosBottomPipe = bottomPipe.transform.localPosition;
        
        //Debug.Log(localPosTopPipe.y + "+" + -topDiff);
        localPosTopPipe.y += -topDiff;
        //Debug.Log("Top Pipe Y Position: " + localPosTopPipe.y);

        //Debug.Log(localPosBottomPipe.y + "+" + bottomDiff);
        localPosBottomPipe.y += bottomDiff;
        //Debug.Log("Bottom Pipe Y Position: " + localPosBottomPipe.y);

        topPipe.transform.localPosition = localPosTopPipe;
        bottomPipe.transform.localPosition = localPosBottomPipe;

        if(randomizedVerticalPos) 
            verticalPosLvl = Random.Range(-1, 2) ;

        

        Vector3 currentPos = transform.position;
        currentPos.y = verticalPosLvl;
        transform.position = currentPos;

        Debug.Log("Vertical Position Level: " + verticalPosLvl);
        Debug.Log("Pipes Position y: " + transform.position.y);








        // calculate score area position based on the top and bottom pipe positions


    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x < deathRange)
        {
            Destroy(gameObject);
        }
    }

    
}
