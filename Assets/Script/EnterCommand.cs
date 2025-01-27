using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public enum State
{
    Wait,
    Enter,
    Execute
}

public class EnterCommand : MonoBehaviour
{
    [SerializeField] float enterTime, waitTime;

    public State state = State.Wait;
    List<KeyCode> command = new List<KeyCode>(16);

    Interpreter interpreter;
    ActionManager actionManager;
    public GameUIManager gameUIManager;

    void Awake()
    {
        interpreter = GetComponent<Interpreter>();
        actionManager = GetComponent<ActionManager>();
    }

    void Update()
    {
        if(state == State.Wait && Input.anyKey)
        {
            for(int i = 0; i < 9; i++)
            {
                if(i == 4) continue;

                if(Input.GetKeyDown(KeyCode.Keypad1 + i))
                {
                    command.Add(KeyCode.Keypad1 + i);
                    state = State.Enter;
                    StartCoroutine(Count());
                }
            }
        }
        else if(state == State.Enter && Input.anyKey)
        {
            for(int i = 0; i < 9; i++)
            {
                if(Input.GetKeyDown(KeyCode.Keypad1 + i))
                {
                    command.Add(KeyCode.Keypad1 + i);
                }
            }
        }
    }


    IEnumerator Count()
    {
        Debug.Log("Enter start");
        yield return new WaitForSeconds(enterTime);

        state = State.Execute;

        (string, Direction, int[]) action = interpreter.Interprete(command);
        actionManager.ExecuteAction(action.Item1, action.Item2, action.Item3);

        Debug.Log("Enter end");

        yield return new WaitForSeconds(waitTime);

        command.Clear();
        state = State.Wait;

        Debug.Log("Now Wait");
    }
}
