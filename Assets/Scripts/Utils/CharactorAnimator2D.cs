using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Custom Animator for 2D sprite based charactors
public class CharactorAnimator2D: MonoBehaviour
{
    [SerializeField] private List<Sprite> walkDownSprites;
    [SerializeField] private List<Sprite> walkUpSprites;
    [SerializeField] private List<Sprite> walkRightSprites;
    [SerializeField] private List<Sprite> walkLeftSprites;

    //Parameters
    public float MoveX { get; set; }
    public float MoveY { get; set; }
    public bool IsMoving { get; set; }

    //States
    private SpriteAnimator walkDownAnim;
    private SpriteAnimator walkUpAnim;
    private SpriteAnimator walkRightAnim;
    private SpriteAnimator walkLeftAnim;

    private SpriteAnimator currentAnimator;
    private bool wasPreviouslyMoving = false;

    //References
    private SpriteRenderer spriteRenderer;

    //Connect references
    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        walkDownAnim = new SpriteAnimator(spriteRenderer, walkDownSprites);
        walkUpAnim = new SpriteAnimator(spriteRenderer, walkUpSprites);
        walkRightAnim = new SpriteAnimator(spriteRenderer, walkRightSprites);
        walkLeftAnim = new SpriteAnimator(spriteRenderer, walkLeftSprites);

        currentAnimator = walkDownAnim;
    }
    //Play animation based on MoveX and MoveY
    private void Update()
    {
        SpriteAnimator prevAnim = currentAnimator;

        if (MoveX ==1)
        {
            currentAnimator = walkRightAnim;
        }else if (MoveX == -1)
        {
            currentAnimator = walkLeftAnim;
        }else if(MoveY == 1)
        {
            currentAnimator = walkUpAnim;
        }else if (MoveY == -1)
        {
            currentAnimator = walkDownAnim;
        }

        if(prevAnim != currentAnimator || wasPreviouslyMoving != IsMoving)
        {
            currentAnimator.Start();
        }

        if (IsMoving)
        {
            currentAnimator.DoUpdate();
        }
        else
        {
            spriteRenderer.sprite = currentAnimator.frames[0];
        }
        wasPreviouslyMoving = IsMoving;
    }

}