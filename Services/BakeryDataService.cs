using OliveBranchBakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.IO;

namespace OliveBranchBakes.Services

    //handles the saving and loading of bakery data
    //uses a JSON file to preserve products, customers, and orders when the application closes
{
    public class BakeryDataService
    {
        //stores the location of the bakery data file
       private readonly string filePath =
       Path.Combine(
           Environment.GetFolderPath(
               Environment.SpecialFolder.LocalApplicationData),
           "OliveBranchBakes",
           "bakerydata.json");


        //loads previously saved bakery information
        //if there isn't a file that exists, it will create a new empty BakeryData object
        public BakeryData LoadData()
        {
            //checks whether a saved data file exists
            if (!File.Exists(filePath))
                return new BakeryData();

            //reads the saved JSON information from the file
            string json = File.ReadAllText(filePath);

            //converts the JSON information back into a BakeryData object
            return JsonSerializer.Deserialize<BakeryData>(json)
                ?? new BakeryData();
        }

        //saves the current bakery information to a new JSON file
        public void SaveData(BakeryData data)
        {
           //get the fodler where the data will be stored
            string? directory = Path.GetDirectoryName(filePath);

            //creates the folder if it doesn't already exist
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            //converts the bakery information into a readable JSON format
            string json = JsonSerializer.Serialize(
                data,
                new JsonSerializerOptions { WriteIndented = true });

            //writes the JSON information to the saved data file
            File.WriteAllText(filePath, json);
        }
    }
}