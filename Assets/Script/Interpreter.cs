using System.Collections.Generic;
using UnityEngine;

public enum Direction
{
    None,
    R, U, L, D
}

public class CommandInfo
{
    int len;
    public Direction dir;
    public int[] command;
    bool checkReverse;

    public CommandInfo(int len, Direction dir, int[] command, bool checkReverse)
    {
        this.len = len;
        this.dir = dir;
        this.command = command;
        this.checkReverse = checkReverse;
    }

    public bool IsMatched(List<KeyCode> inputCommand)
    {
        int inputLen = inputCommand.Count;

        if(inputLen != len) return false;
        
        for(int i = 0; i < len; i++) // 정방향
        {
            if(inputCommand[i] != (KeyCode.Keypad0 + command[i]))
                goto A;
        }
        return true;

        A:
        if(!checkReverse) return false;

        for(int i = 0; i < len; i++) // 역방향
        {
            if(inputCommand[i] != (KeyCode.Keypad0 + command[len - i - 1]))
                return false;
        }

        return true;
    }
}

public class Interpreter : MonoBehaviour
{
    List<CommandInfo> charge, reflect, wave;
    public GameManager gm;

    void Awake()
    {
        charge = new List<CommandInfo>(4);
        reflect = new List<CommandInfo>(4);
        wave = new List<CommandInfo>(4);
        
        charge.Add(new CommandInfo(3, Direction.U, new int[3] {2, 5, 8}, false));
        charge.Add(new CommandInfo(3, Direction.R, new int[3] {4, 5, 6}, false));
        charge.Add(new CommandInfo(3, Direction.D, new int[3] {8, 5, 2}, false));
        charge.Add(new CommandInfo(3, Direction.L, new int[3] {6, 5, 4}, false));

        reflect.Add(new CommandInfo(3, Direction.U, new int[3] {7, 8, 9}, true));
        reflect.Add(new CommandInfo(3, Direction.R, new int[3] {3, 6, 9}, true));
        reflect.Add(new CommandInfo(3, Direction.D, new int[3] {1, 2, 3}, true));
        reflect.Add(new CommandInfo(3, Direction.L, new int[3] {1, 4, 7}, true));

        wave.Add(new CommandInfo(5, Direction.U, new int[5] {4, 7, 8, 9, 6}, true));
        wave.Add(new CommandInfo(5, Direction.R, new int[5] {8, 9, 6, 3, 2}, true));
        wave.Add(new CommandInfo(5, Direction.D, new int[5] {6, 3, 2, 1, 4}, true));
        wave.Add(new CommandInfo(5, Direction.L, new int[5] {2, 1, 4, 7, 8}, true));
    }

    public (string, Direction, int[]) Interprete(List<KeyCode> command)
    {
        if(gm.levelNum > 1)
        {
            foreach(CommandInfo command1 in wave)
            {
                if(command1.IsMatched(command))
                {
                    return ("Wave", command1.dir, command1.command);
                }
            }
        }
        
        if(gm.levelNum > 0)
        {
            foreach(CommandInfo command1 in reflect)
            {
                if(command1.IsMatched(command))
                {
                    return ("Reflect", command1.dir, command1.command);
                }
            }
        }
        
        
        
        foreach(CommandInfo command1 in charge)
        {
            if(command1.IsMatched(command))
            {
                return ("Charge", command1.dir, command1.command);
            }
        }
        
        int len = Mathf.Min(2, command.Count);
        string temp = "";

        for(int i = 0; i < len; i++)
            temp += (char)(command[i] - KeyCode.Keypad0 + '0');

        return (temp, Direction.None, null);
    }
}
