using Microsoft.Xna.Framework;
using System;

namespace monogame_bevo_pacman.Core;

public class Animation
{
    private float _elapsedTime;

    public int FrameCount { get; }
    public int CurrentFrame { get; private set; }
    public float FrameDuration { get; }
    public bool IsLooping { get; }

    public Animation(int frameCount, float frameDuration, bool isLooping = true)
    {
        FrameCount = Math.Max(1, frameCount);
        FrameDuration = Math.Max(0.01f, frameDuration);
        IsLooping = isLooping;
    }

    // Advances the frame timer and loops or clamps the current frame.
    public void Update(GameTime gameTime)
    {
        if (FrameCount <= 1)
        {
            return;
        }

        _elapsedTime += (float)gameTime.ElapsedGameTime.TotalSeconds;

        while (_elapsedTime >= FrameDuration)
        {
            _elapsedTime -= FrameDuration;
            CurrentFrame++;

            if (CurrentFrame >= FrameCount)
            {
                CurrentFrame = IsLooping ? 0 : FrameCount - 1;
            }
        }
    }

    // Restarts the animation from its first frame.
    public void Reset()
    {
        CurrentFrame = 0;
        _elapsedTime = 0f;
    }
}
