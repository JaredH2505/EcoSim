using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Basic data container class for spite based animation
public class SpriteAnimator
{
    public SpriteRenderer renderer;
    public List<Sprite> frames;
    public float timePerFrame;

    int currentFrame;
    float timer;

    //Constructor, sets up internal state
    public SpriteAnimator(SpriteRenderer spriteRenderer, List<Sprite> frames, float frameTime = 0.16f)
    {
        renderer = spriteRenderer;
        this.frames = frames;
        timePerFrame = frameTime;
    }

    //Start animaion
    public void Start()
    {
        currentFrame = 0;
        timer = 0f;
        renderer.sprite = frames[currentFrame];
    }
    //Play animation
    public void DoUpdate()
    {
        timer += Time.deltaTime;
        if(timer > timePerFrame)
        {
            currentFrame = (currentFrame + 1) % frames.Count;
            renderer.sprite = frames[currentFrame];
            timer -= timePerFrame;
        }
    }

}
