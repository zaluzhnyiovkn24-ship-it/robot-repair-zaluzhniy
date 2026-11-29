using System.Collections.Generic;
using UnityEngine;

// Плита-перемикач: коли робот на неї ступає, двері відчиняються на openTime секунд.
// Кілька плит на одні двері: двері відчинені, поки відчинено хоча б від однієї.
public class TimedSwitch : MonoBehaviour
{
    public GameObject door;
    public float openTime = 4.0f;
    // галочка Active: вимкнена - двері відчинені завжди (рівень без твіста)
    public bool active = true;
    public SpriteRenderer plate;
    public Color idleColor = new Color(0.45f, 0.35f, 0.7f);
    public Color pressedColor = new Color(1f, 0.95f, 0.5f);

    static readonly List<TimedSwitch> all = new List<TimedSwitch>();

    float openUntil;

    void OnEnable() { all.Add(this); }
    void OnDisable() { all.Remove(this); }

    void Start()
    {
        if (!active)
        {
            door.SetActive(false);
        }
        SetPlate(idleColor);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!active || other.GetComponent<PlayerController>() == null)
        {
            return;
        }
        openUntil = Time.time + openTime;
    }

    float Remaining()
    {
        return Mathf.Max(0f, openUntil - Time.time);
    }

    void Update()
    {
        if (!active)
        {
            return;
        }

        // залишок часу для цих дверей: найбільший серед плит
        float best = 0f;
        TimedSwitch first = null;
        foreach (TimedSwitch s in all)
        {
            if (s.door != door) continue;
            if (first == null) first = s;
            best = Mathf.Max(best, s.Remaining());
        }

        bool open = best > 0f;
        if (door.activeSelf == open)
        {
            door.SetActive(!open);
        }

        // плита: блимає в останню секунду, жовта, поки відчинено
        float mine = Remaining();
        if (mine <= 0f) SetPlate(idleColor);
        else if (mine < 1f) SetPlate(Mathf.FloorToInt(mine * 6f) % 2 == 0 ? idleColor : pressedColor);
        else SetPlate(pressedColor);

        // лише одна плита на двері звітує в HUD
        if (first == this && UIHandler.instance != null)
        {
            UIHandler.instance.SetDoorTimer(best);
        }
    }

    void SetPlate(Color c)
    {
        if (plate != null)
        {
            plate.color = c;
        }
    }
}
