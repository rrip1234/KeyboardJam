using UnityEngine;
using UnityEngine.Events;

public class ActionManager : MonoBehaviour
{
    EnterCommand enterCommand;
    GridManager[] grids = new GridManager[9];

    void Awake()
    {
        enterCommand = GetComponent<EnterCommand>();

        for(int i = 0; i < 9; i++)
            grids[i] = transform.GetChild(i).GetComponent<GridManager>();
    }
    
    public UnityEvent<Direction> charge, reflect, wave;
    public UnityEvent<string> punch;

    public void ExecuteAction(string name, Direction dir, int[] command)
    {
       // for(int i = 0; i < 9; i++)
        //    grids[i].LightSquare(name, command);

        switch(name)
        {
        case "Charge":
            charge?.Invoke(dir);
            break;
        case "Reflect":
            reflect?.Invoke(dir);
            break;
        case "Wave":
            wave?.Invoke(dir);
            break;
        default:
            punch?.Invoke(name);
            break;
        }
    }
}
