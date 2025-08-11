using UnityEngine;
using System.Collections.Generic;

public class ECGLineBehavior : MonoBehaviour
{
    public LineRenderer lineRenderer;
    public float xSpacing = 0.1f; // spacing between points in the x direction
    public float scrollSpeed = 6f; // speed at which the line scrolls
    public float pointRate = 60f; // rate at which points are added (points per second)
    public float cutOffX = -10f; // x position at which the line stops being drawn

    private float timeSinceLastPoint = 0f;

    private List<Vector3> points = new List<Vector3>();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lineRenderer.positionCount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        // adjust scroll speed based on point spacing and rate
        scrollSpeed = xSpacing * pointRate;

        // accumulate time
        timeSinceLastPoint += Time.deltaTime;

        // spawn new point only at fixed time intervals
        float pointInterval = 1f / pointRate; // how often to add points
        while (timeSinceLastPoint >= pointInterval) {
            points.Add(transform.position);
            timeSinceLastPoint -= pointInterval;
        }

        // scroll the line left
        for (int i = 0; i < points.Count; i++) {
            points[i] += Vector3.left * scrollSpeed * Time.deltaTime;
        }

        // remove points off screen
        if(points.Count > 0 && points[0].x < cutOffX) {
            points.RemoveAt(0);
        }

        // update line renderer with new points
        lineRenderer.positionCount = points.Count;
        lineRenderer.SetPositions(points.ToArray());
    }
}
