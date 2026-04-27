using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using JetBrains.Annotations;

public class GenerateTetraminos : MonoBehaviour
{
    private bool generate_tetramino;
    private TetraminoControl Tetramino_Enabled;
    private GameObject Camera;
    private string[] colors = { "RedLight", "OrangeLight", "YellowLight", "GreenLight", "CyanLight", "BlueLight", "PurpleLight" };

    private int Current_Rnd_Tetramino;
    private int Next_Rnd_Tetramino;
    void Start()
    {
        generate_tetramino = true;
        Camera = GameObject.Find("Main Camera");
        Tetramino_Enabled = Camera.GetComponent<TetraminoControl>();

        Current_Rnd_Tetramino = UnityEngine.Random.Range(0, 7);
        Next_Rnd_Tetramino = UnityEngine.Random.Range(0, 7);
    }

    private void Generate_Tetramino(int Rnd_Tetramino, bool next)
    {
        GameObject[] block = new GameObject[4];
        for (int i = 0; i < 4; i++)
        {
            block[i] = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block[i].gameObject.tag = "Block";

            Material newMat = Resources.Load(colors[Rnd_Tetramino], typeof(Material)) as Material;
            block[i].GetComponent<Renderer>().material = newMat;

            if (!next)
            {
                Tetramino_Enabled.Add_enabled_block(block[i]);
            }
            else
            {
                Tetramino_Enabled.Add_next_block(block[i]);
            }
        }

        if(!next)
        {
            if (Rnd_Tetramino == 0) // Z
            {
                block[0].transform.position = new Vector3(4, 22, 0);
                block[1].transform.position = new Vector3(5, 22, 0);
                block[2].transform.position = new Vector3(5, 21, 0);
                block[3].transform.position = new Vector3(6, 21, 0);
            }
            else if (Rnd_Tetramino == 1) // L
            {
                block[0].transform.position = new Vector3(4, 21, 0);
                block[1].transform.position = new Vector3(5, 21, 0);
                block[2].transform.position = new Vector3(6, 21, 0);
                block[3].transform.position = new Vector3(6, 22, 0);
            }
            else if (Rnd_Tetramino == 2) // O
            {
                block[0].transform.position = new Vector3(5, 21, 0);
                block[1].transform.position = new Vector3(6, 21, 0);
                block[2].transform.position = new Vector3(5, 22, 0);
                block[3].transform.position = new Vector3(6, 22, 0);
            }
            else if (Rnd_Tetramino == 3) // S
            {
                block[0].transform.position = new Vector3(4, 21, 0);
                block[1].transform.position = new Vector3(5, 21, 0);
                block[2].transform.position = new Vector3(5, 22, 0);
                block[3].transform.position = new Vector3(6, 22, 0);
            }
            else if (Rnd_Tetramino == 4) // I
            {
                block[0].transform.position = new Vector3(4, 21, 0);
                block[1].transform.position = new Vector3(5, 21, 0);
                block[2].transform.position = new Vector3(6, 21, 0);
                block[3].transform.position = new Vector3(7, 21, 0);
            }
            else if (Rnd_Tetramino == 5) // J
            {
                block[0].transform.position = new Vector3(4, 21, 0);
                block[1].transform.position = new Vector3(5, 21, 0);
                block[2].transform.position = new Vector3(6, 21, 0);
                block[3].transform.position = new Vector3(4, 22, 0);
            }
            else if (Rnd_Tetramino == 6) // T
            {
                block[0].transform.position = new Vector3(4, 21, 0);
                block[1].transform.position = new Vector3(5, 21, 0);
                block[2].transform.position = new Vector3(6, 21, 0);
                block[3].transform.position = new Vector3(5, 22, 0);
            }

            Tetramino_Enabled.Set_Enabled_Tetramino(Rnd_Tetramino);
            generate_tetramino = false;
        }
        else
        {
            if (Rnd_Tetramino == 0) // Z
            {
                block[0].transform.position = new Vector3(15, 15, 0);
                block[1].transform.position = new Vector3(16, 15, 0);
                block[2].transform.position = new Vector3(16, 14, 0);
                block[3].transform.position = new Vector3(17, 14, 0);
            }
            else if (Rnd_Tetramino == 1) // L
            {
                block[0].transform.position = new Vector3(15, 14, 0);
                block[1].transform.position = new Vector3(16, 14, 0);
                block[2].transform.position = new Vector3(17, 14, 0);
                block[3].transform.position = new Vector3(17, 15, 0);
            }
            else if (Rnd_Tetramino == 2) // O
            {
                block[0].transform.position = new Vector3(16, 14, 0);
                block[1].transform.position = new Vector3(17, 14, 0);
                block[2].transform.position = new Vector3(16, 15, 0);
                block[3].transform.position = new Vector3(17, 15, 0);
            }
            else if (Rnd_Tetramino == 3) // S
            {
                block[0].transform.position = new Vector3(14, 14, 0);
                block[1].transform.position = new Vector3(15, 14, 0);
                block[2].transform.position = new Vector3(16, 15, 0);
                block[3].transform.position = new Vector3(17, 15, 0);
            }
            else if (Rnd_Tetramino == 4) // I
            {
                block[0].transform.position = new Vector3(15, 14, 0);
                block[1].transform.position = new Vector3(16, 14, 0);
                block[2].transform.position = new Vector3(17, 14, 0);
                block[3].transform.position = new Vector3(18, 14, 0);
            }
            else if (Rnd_Tetramino == 5) // J
            {
                block[0].transform.position = new Vector3(15, 14, 0);
                block[1].transform.position = new Vector3(16, 14, 0);
                block[2].transform.position = new Vector3(17, 14, 0);
                block[3].transform.position = new Vector3(15, 15, 0);
            }
            else if (Rnd_Tetramino == 6) // T
            {
                block[0].transform.position = new Vector3(15, 14, 0);
                block[1].transform.position = new Vector3(16, 14, 0);
                block[2].transform.position = new Vector3(17, 14, 0);
                block[3].transform.position = new Vector3(16, 15, 0);
            }
        }
        

    }
        void Update()
        {
        if (generate_tetramino)
        {
            Generate_Tetramino(Next_Rnd_Tetramino, true);
            Generate_Tetramino(Current_Rnd_Tetramino, false);

            Current_Rnd_Tetramino = Next_Rnd_Tetramino;
            Next_Rnd_Tetramino = UnityEngine.Random.Range(0, 7);
        

        }
        }

        public void Set_Tetramino_Block(bool value)
    {
        generate_tetramino = value;
    }
}
