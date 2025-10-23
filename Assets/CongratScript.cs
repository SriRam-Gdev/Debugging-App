using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CongratScript : MonoBehaviour
{
    public TextMesh Text;                 // Assign this in the Inspector
    public ParticleSystem SparksParticles; // Assign this too

    private List<string> TextToDisplay;   // Stores lines to display

    private float RotatingSpeed;
    private float TimeToNextText;

    private int CurrentText;

    void Start()
    {
        // Initialize the list before using it
        TextToDisplay = new List<string>();

        // Setup initial values
        TimeToNextText = 0.0f;
        CurrentText = 0;
        RotatingSpeed = 1.0f;

        // Add the text you want to cycle through
        TextToDisplay.Add("Congratulation");
        TextToDisplay.Add("All Errors Fixed");

        // Make sure Text and ParticleSystem are assigned
        if (Text != null)
            Text.text = TextToDisplay[0];

        if (SparksParticles != null)
            SparksParticles.Play();
    }

    void Update()
    {
        // Rotate the text slowly for a nice effect
        if (Text != null)
            Text.transform.Rotate(Vector3.up * RotatingSpeed);

        // Timer logic for changing text
        TimeToNextText += Time.deltaTime;

        if (TimeToNextText > 1.5f)
        {
            TimeToNextText = 0.0f;

            CurrentText++;
            if (CurrentText >= TextToDisplay.Count)
                CurrentText = 0;

            if (Text != null)
                Text.text = TextToDisplay[CurrentText];
        }
    }
}
