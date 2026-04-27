using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class TetraminoControl : MonoBehaviour
{
    private GenerateTetraminos script;
    private GameObject Camera;

    private float timeRemaining;

    private List<GameObject> enabled_block;
    private List<GameObject> disabled_block;

    private bool leftmove;
    private float leftmovetime;
    private bool rightmove;
    private float rightmovetime;
    private bool downmove;
    private float downmovetime;

    private int enable_tetramino;
    private int position;
    private bool upmove;
    private float upmovetime;

    private List<GameObject> next_blocks;



    private void Start()
    {
        Camera = GameObject.Find("Main Camera");
        script = Camera.GetComponent<GenerateTetraminos>();
        timeRemaining = ScoreManager.Instance.GetFallSpeed();

        enabled_block = new List<GameObject>();
        disabled_block = new List<GameObject>();

        leftmove = true;
        leftmovetime = 0.3f;
        rightmove = true;
        rightmovetime = 0.3f;
        downmove = true;
        downmovetime = 0.1f;

        enable_tetramino = -1;
        position = 1;
        upmove = true;
        upmovetime = 0.5f;

       next_blocks = new List<GameObject>();
    }

    private bool DownLimit()
    {
        bool limit = false;

        foreach (GameObject enableblock in enabled_block.ToArray())
        {
            if (enableblock.transform.position.y <= 1f)
            {
                limit = true;
                break;
            }

        }
        if (!limit)
        {
            foreach (GameObject disabledblock in disabled_block)
            {
                foreach (GameObject enableblock in enabled_block.ToArray())
                {
                    if (enableblock.transform.position.x == disabledblock.transform.position.x &&
                    enableblock.transform.position.y == disabledblock.transform.position.y + 1f)
                    {
                        limit = true;
                        break;

                    }
                }
                if (limit)
                {
                    break;
                }
            }
        }
        return limit;
    }

    private bool LeftLimit()
    {
        bool limit = false;
        foreach (GameObject enableblock in enabled_block.ToArray())
        {

            if (enableblock.transform.position.x <= 1f)
            {
                limit = true;
                 
            }
        }

        if (!limit)
        {
            foreach (GameObject disabledblock in disabled_block)
            {
                foreach (GameObject enableblock in enabled_block.ToArray())
                {
                    if (enableblock.transform.position.y == disabledblock.transform.position.y &&
                    enableblock.transform.position.x == disabledblock.transform.position.x + 1f)
                    {
                        limit = true;
                        break;
                    }
                }
                if (limit)
                {
                    
                    break;
                }
            }
            
        }
        return limit;
    }

    private bool RightLimit()
    {
        bool limit = false;
        foreach (GameObject enableblock in enabled_block.ToArray())
        {
            if (enableblock.transform.position.x >= 10f)
            {
                limit = true;
            }
        }
        if (!limit)
        {
            foreach (GameObject disableblock in disabled_block)
            {
                foreach (GameObject enableblock in enabled_block.ToArray())
                {
                    if (enableblock.transform.position.y == disableblock.transform.position.y &&
                    enableblock.transform.position.x == disableblock.transform.position.x - 1f)
                    {
                        limit = true;
                        break;

                    }
                }
                if (limit)
                {
                    break;
                }

            }
        }
        return limit;
    }
    public void Check_CompleteRows()
    {
        int cleared_lines_count = 0;

        for (int i = 1; i < 21; i++)
        {
            int complete_rows = 0;
            foreach (GameObject disableblock in disabled_block.ToArray())
            {
                if (disableblock.transform.position.y == i)
                {
                    complete_rows++;
                }
            }
            if (complete_rows > 9)
            {
                foreach (GameObject disableblock in disabled_block.ToArray())
                {
                    if (disableblock.transform.position.y == i)
                    {
                        disabled_block.Remove(disableblock);
                        Destroy(disableblock);
                    }
                }
                foreach (GameObject disableblock in disabled_block.ToArray())
                {
                    if (disableblock.transform.position.y > i)
                    {
                        disableblock.transform.position += new Vector3(0, -1, 0);
                    }
                }
                cleared_lines_count++;

                i--;
            }
        }
        if (cleared_lines_count > 0)
        {
            ScoreManager.Instance.AddScore(cleared_lines_count);
        }
    }
    public void Enabled_to_Disabled()
    {
        string[] colors = { "Red", "Orange", "Yellow", "Green", "Cyan", "Blue", "Purple" };
        foreach (GameObject block in enabled_block.ToArray())
        {
            disabled_block.Add(block);
            Material newMat = Resources.Load(colors[enable_tetramino], typeof(Material)) as Material;
            block.GetComponent<Renderer>().material = newMat;
        }
        foreach (GameObject block in next_blocks.ToArray())
        {
            Destroy(block);
        }
        enabled_block.Clear();
        Check_CompleteRows();
        script.Set_Tetramino_Block(true);
        position = 1;
    }
    private void SoftDrop()
    {
        if (!DownLimit())
        {
            foreach (GameObject block in enabled_block.ToArray())
            {
                block.transform.position = new Vector3(block.transform.position.x, block.transform.position.y - 1f, 0);
            }
        }
        else
        {
            Enabled_to_Disabled();
        }
    }

    private bool Rotation_Limit(GameObject[] blocks, int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4)
    {
        bool my_limit = false;

        float new_x1 = blocks[0].transform.position.x + x1;
        float new_x2 = blocks[1].transform.position.x + x2;
        float new_x3 = blocks[2].transform.position.x + x3;
        float new_x4 = blocks[3].transform.position.x + x4;

        float new_y1 = blocks[0].transform.position.y + y1;
        float new_y2 = blocks[1].transform.position.y + y2;
        float new_y3 = blocks[2].transform.position.y + y3;
        float new_y4 = blocks[3].transform.position.y + y4;

        if((new_x1 < 1f || new_x1 > 10f) || (new_x2 < 1f || new_x2 > 10f) || 
          (new_x3 < 1f  || new_x3 > 10f) || (new_x4 < 1f || new_x4 > 10f))
        {
            my_limit = true;
        }

        if ((new_y1 < 1f  || new_y1 > 20f) || (new_y2 < 1f  || new_y2 > 20f) ||
            (new_y3 < 1f  || new_y3 > 20f) || (new_y4 < 1f  || new_y4 > 20f))
        {
            my_limit = true;
        }

        if(!my_limit)
        {
            foreach (GameObject disableblock in disabled_block.ToArray())
            {
                if(disableblock.transform.position.x == new_x1 && disableblock.transform.position.y == new_y1 ||
                   disableblock.transform.position.x == new_x2 && disableblock.transform.position.y == new_y2 ||
                   disableblock.transform.position.x == new_x3 && disableblock.transform.position.y == new_y3 ||
                   disableblock.transform.position.x == new_x4 && disableblock.transform.position.y == new_y4)
                {
                    my_limit = true;
                    break;
                }
            }
        }
        return my_limit;
    }

    private void Set_to_New_Position(GameObject[] blocks, int x1, int y1, int x2, int y2, int x3, int y3, int x4, int y4)
    {
        if(!Rotation_Limit(blocks, x1, y1, x2, y2, x3, y3, x4, y4))
        {
            blocks[0].transform.position = new Vector3(blocks[0].transform.position.x + x1,
                blocks[0].transform.position.y + y1, 0);
            blocks[1].transform.position = new Vector3(blocks[1].transform.position.x + x2,
                blocks[1].transform.position.y + y2, 0);
            blocks[2].transform.position = new Vector3(blocks[2].transform.position.x + x3,
                blocks[2].transform.position.y + y3, 0);
            blocks[3].transform.position = new Vector3(blocks[3].transform.position.x + x4,
                blocks[3].transform.position.y + y4, 0);
        }
        else
        {
            if(position == 0)
            {
                position = 4;
            }
            position--;
        }
    }

    private void Rotate_Tetramino()
    {
        position++;
        GameObject[] blocks = enabled_block.ToArray();

        if (enable_tetramino == 0) // Z
        {
            if (position == 2)
            {
                Set_to_New_Position(blocks, 1, 1, 0, 0, -1, 1, -2, 0);
            }
            else if (position == 3)
            {
                Set_to_New_Position(blocks, 1, -1, 0, 0, 1, 1, 0, 2);
            }
            else if (position == 4)
            {
                position = 0;
                Set_to_New_Position(blocks, -1, -1, 0, 0, 1, -1, 2, 0);
            }
            else if (position == 1)
            {
                    Set_to_New_Position(blocks, -1, 1, 0, 0, -1, -1, 0, -2);
            }

        }
        else if (enable_tetramino == 1) // L
        {
            if (position == 2)
            {
                Set_to_New_Position(blocks, 1, 1, 0, 0, -1, -1, 0, -2);
            }
            else if (position == 3)
            {
                Set_to_New_Position(blocks, 1, -1, 0, 0, -1, 1, -2, 0);
            }
            else if (position == 4)
            {
                position = 0;
                Set_to_New_Position(blocks, -1, -1, 0, 0, 1, 1, 0, 2);
            }
            else if (position == 1)
            {
                Set_to_New_Position(blocks, -1, 1, 0, 0, 1, -1, 2, 0);
            }

        }
        else if (enable_tetramino == 3) // S
        {
            if (position == 2)
            {
                Set_to_New_Position(blocks, 1, 1, 0, 0, 1, -1, 0, -2);
            }
            else if (position == 3)
            {
                Set_to_New_Position(blocks, 1, -1, 0, 0, -1, -1, -2, 0);
            }
            else if (position == 4)
            {
                position = 0;
                Set_to_New_Position(blocks, -1, -1, 0, 0, -1, 1, 0, 2);
            }
            else if (position == 1)
            {
                Set_to_New_Position(blocks, -1, 1, 0, 0, 1, 1, 2, 0);
            }

        }
        else if (enable_tetramino == 4) // I
        {
            if (position == 2)
            {
                Set_to_New_Position(blocks, 2, -1, 1, 0, 0, 1, -1, 2);
            }
            else if (position == 3)
            {
                Set_to_New_Position(blocks, 1, 2, 0, 1, -1, 0, -2, -1);
            }
            else if (position == 4)
            {
                position = 0;
                Set_to_New_Position(blocks, -2, 1, -1, 0, 0, -1, 1, -2);
            }
            else if (position == 1)
            {
                Set_to_New_Position(blocks, -1, -2, 0, -1, 1, 0, 2, 1);
            }

        }
        else if (enable_tetramino == 5) // J
        {
            if (position == 2)
            {
                Set_to_New_Position(blocks, 1, 1, 0, 0, -1, -1, 2, 0);
            }
            else if (position == 3)
            {
                Set_to_New_Position(blocks, 1, -1, 0, 0, -1, 1, 0, -2);
            }
            else if (position == 4)
            {
                position = 0;
                Set_to_New_Position(blocks, -1, -1, 0, 0, 1, 1, -2, 0);
            }
            else if (position == 1)
            {
                Set_to_New_Position(blocks, -1, 1, 0, 0, 1, -1, 0, 2);
            }

        }
        else if (enable_tetramino == 6) // T
        {
            if (position == 2)
            {
                Set_to_New_Position(blocks, 1, 1, 0, 0, -1, -1, 1, -1);
            }
            else if (position == 3)
            {
                Set_to_New_Position(blocks, 1, -1, 0, 0, -1, 1, -1, -1);
            }
            else if (position == 4)
            {
                position = 0;
                Set_to_New_Position(blocks, -1, -1, 0, 0, 1, 1, -1, 1);
            }
            else if (position == 1)
            {
                Set_to_New_Position(blocks, -1, 1, 0, 0, 1, -1, 1, 1);
            }

        }
    } 
    void Update()
    {
        timeRemaining -= Time.deltaTime;

        if (timeRemaining < 0)
        {
            timeRemaining = ScoreManager.Instance.GetFallSpeed();
            SoftDrop();
        }

        leftmovetime -= Time.deltaTime;
        if (leftmovetime < 0)
        {
            leftmovetime = 0.3f;
            leftmove = true;
        }
        rightmovetime -= Time.deltaTime;
        if (rightmovetime < 0)
        {
            rightmovetime = 0.3f;
            rightmove = true;
        }
        downmovetime -= Time.deltaTime;
        if (downmovetime < 0)
        {
            downmovetime = 0.05f;
            downmove = true;
        }
        upmovetime -= Time.deltaTime;
        if (upmovetime < 0)
        {
            upmovetime = 0.5f;
            upmove = true;
        }

        if (Input.GetKey(KeyCode.LeftArrow) && leftmove && !LeftLimit())
        {
            leftmove = false;
            foreach (GameObject block in enabled_block.ToArray())
            {
                block.transform.position = new Vector3(block.transform.position.x - 1f,
                    block.transform.position.y, 0);
            }
        }

        if (Input.GetKey(KeyCode.RightArrow) && rightmove && !RightLimit())
        {
            rightmove = false;
            foreach (GameObject block in enabled_block.ToArray())
            {
                block.transform.position = new Vector3(block.transform.position.x + 1f,
                     block.transform.position.y, 0);
            }
        }
        if (Input.GetKey(KeyCode.DownArrow) && downmove)
        {
            downmove = false;
            SoftDrop();
        }
        if (Input.GetKey(KeyCode.UpArrow) && upmove)
        {
            upmove = false;
            Rotate_Tetramino();
        }
    }

    public void Add_enabled_block(GameObject value)
    {
        enabled_block.Add(value);
    }
    public void Set_Enabled_Tetramino(int value)
    {
        enable_tetramino = value;
    }
    public void Add_next_block(GameObject value)
    {
        next_blocks.Add(value);
    }
}

