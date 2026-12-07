using System.Collections.Generic;
using UnityEngine;

public class StarDataReader : MonoBehaviour
{

    public List<StarData> stars = new List<StarData>();
    //makes a new list struct for my data
      public bool dataLoaded = false;


    public void ReadStarData(string datafile)
    {
        Debug.Log("ReadStarData was called");
        string[] lines = datafile.Split('\n');
        //creates array of values from CSV text
        //splits the text when there is a new line so you only get 1 star per array
        // start at 1 because 0 isn't star data
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;
            //so the program doesn't count spaces
            string[] values = lines[i].Split(',');
            
            //splits the values at the comma
            StarData star = new StarData();
            //new star object - at the minute I'm only querying for name, RA, dec, and spectral type
            if (values.Length <= 4)// stops an out of bounds error if there are less than 4 values
            {
                star.name = values[0].Trim().Trim('"');
                if ((float.TryParse(values[1], out float ra)) && (float.TryParse(values[2], out float dec)))
                // runs only if the TryParse method returns true, prevents type errors
                {
                    star.rightAscension = ra;

                    star.declination = dec;
                }
                else
                {
                    Debug.Log("incorrect data type, check query");
                }
                    star.spectralType = values[3].Trim().Trim('"');
                //some stars don't have a spectral type, meaning this could give out of bounds error
                //star fields
                stars.Add(star);
                //Debug.Log("name: " + star.name + star.rightAscension + star.declination + ", spType: " +star.spectralType);
                // adds each star object to the 'stars' list
            }
            else
            {
                Debug.Log("make sure the query is for name, ra, dec, sptype only in correct order");
            }

        }
        Debug.Log("Loaded " + stars.Count + " stars");
        dataLoaded = true;
        //writes it to the console
    }
}