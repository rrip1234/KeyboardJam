using System.Collections;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    GameObject border;
    SpriteRenderer borderRenderer;
    EnterCommand enterCommand;

    int num;
    [SerializeField] float borderTime, punchDelay;

    void Awake()
    {
        enterCommand = transform.GetComponentInParent<EnterCommand>();

        border = transform.GetChild(0).gameObject;

        borderRenderer = border.GetComponent<SpriteRenderer>();

        num = gameObject.name.ToString()[4] - '0';

        border.SetActive(false);
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Keypad0 + num))
        {
            if(enterCommand.state != State.Execute)
                StartCoroutine(LightGrid());
        }
    }

    IEnumerator LightGrid()
    {
        float time = borderTime;

        Color color = borderRenderer.color;
        color.a = 1;
        
        border.SetActive(true);

        while(time > 0)
        {
            time -= 0.02f;
            color.a = time / borderTime;
            borderRenderer.color = color;
            yield return new WaitForSeconds(0.02f);
        }

        border.SetActive(false);
    }
}
