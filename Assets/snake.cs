using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System.Collections;

public class snake : MonoBehaviour
{
    private Vector2 _direction = Vector2.right;
    private List<Transform> _segments = new List<Transform>();
    public Transform segmentPrefab;
    public int initialSize = 4;

    [Header("UI")]
    public TMP_Text restartText; // Drag TMP Text from Canvas in Inspector

    private bool waitingForRestart = false;
    private bool isAlive = true;

    private void Awake()
    {
        // Ensure text starts hidden
        if (restartText != null)
        {
            restartText.gameObject.SetActive(false);
        }
    }

    private void Start()
    {
        ResetState();
    }

    private void Update()
    {
        // Restart logic
        if (!isAlive)
        {
            if (waitingForRestart && Input.GetKeyDown(KeyCode.Space))
            {
                waitingForRestart = false;
                isAlive = true;
                ResetState();

                if (restartText != null)
                {
                    restartText.gameObject.SetActive(false); // hide after restart
                }
            }
            return; // Block movement input when dead
        }

        // Movement input
        if (Input.GetKey(KeyCode.W))
        {
            _direction = Vector2.up;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            _direction = Vector2.down;
        }
        else if (Input.GetKey(KeyCode.A))
        {
            _direction = Vector2.left;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            _direction = Vector2.right;
        }
    }

    private void FixedUpdate()
    {
        if (!isAlive) return; // No movement when dead

        for (int i = _segments.Count - 1; i > 0; i--)
        {
            _segments[i].position = _segments[i - 1].position;
        }

        this.transform.position = new Vector3(
                Mathf.Round(this.transform.position.x) + _direction.x,
                Mathf.Round(this.transform.position.y) + _direction.y,
                0.0f
        );
    }

    private void Grow()
    {
        Transform segment = Instantiate(this.segmentPrefab);
        segment.position = _segments[_segments.Count - 1].position;
        _segments.Add(segment);
    }

    private void ResetState()
    {
        // Remove old segments
        for (int i = 1; i < _segments.Count; i++)
        {
            Destroy(_segments[i].gameObject);
        }

        _segments.Clear();
        _segments.Add(this.transform);

        // Recreate starting snake
        for (int i = 1; i < this.initialSize; i++)
        {
            _segments.Add(Instantiate(this.segmentPrefab));
        }

        this.transform.position = Vector3.zero;
        _direction = Vector2.right;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Food"))
        {
            Grow();
        }
        else if (other.CompareTag("Obstacle"))
        {
            isAlive = false;
            waitingForRestart = true;

            if (restartText != null)
            {
                restartText.gameObject.SetActive(true);
                StartCoroutine(FadeInRestartText());
            }
        }
    }

    private IEnumerator FadeInRestartText()
    {
        float duration = 1f;
        float elapsed = 0f;
        Color c = restartText.color;
        c.a = 0f;
        restartText.color = c;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            c.a = Mathf.Clamp01(elapsed / duration);
            restartText.color = c;
            yield return null;
        }
    }
}
