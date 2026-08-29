using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_4_t_1
{

    internal class Program
    {
        class Recipe
        {
            private string recipeName;
            private List<string> ingredients;
            private string description;

            public Recipe(string recipeName)
            {
                this.recipeName = recipeName;
                this.ingredients = new List<string>(); 
                this.description = "";
            }

            public void AddIngredient(string ingredientName)
            {
                ingredients.Add(ingredientName);
            }
            // Setters
            public void SetRecipeName(string name)
            {
                this.recipeName = name;
            }
            public void SetDescription(string desc)
            {
                this.description = desc;
            }
            // Getters
            public string GetRecipeName()
            {
                return this.recipeName;
            }

            public List<string> GetIngredients()
            {
                return this.ingredients;
            }

            public string GetDescription()
            {
                return this.description;
            }
        }

        class RecipeDriver
        {
            static void Main(string[] args)
            {
                Console.WriteLine(" Create a New Recipe");

                Console.Write("Enter Recipe Name: ");
                string nameInput = Console.ReadLine();
                Recipe myRecipe = new Recipe(nameInput);

                string choice;
                do
                {
                    Console.Write("Enter Ingredient Name: ");
                    string ingredient = Console.ReadLine();

                    myRecipe.AddIngredient(ingredient);

                    Console.Write("Do you want to add another ingredient? (Press any key to continue, 'n' or 'N' to stop): ");
                    choice = Console.ReadLine();

                } while (choice != "n" && choice != "N");

                Console.Write("\nEnter Recipe Description: ");
                string descInput = Console.ReadLine();
                myRecipe.SetDescription(descInput);

                Console.WriteLine($"RECIPE NAME: {myRecipe.GetRecipeName().ToUpper()}");            
                Console.WriteLine("\nINGREDIENTS:");
                int count = 1;
                foreach (string ing in myRecipe.GetIngredients())
                {
                    Console.WriteLine($"{count}. {ing}");
                    count++;
                }
                Console.WriteLine("\nDESCRIPTION:");
                Console.WriteLine(myRecipe.GetDescription());
            }
        }
    }
}
    