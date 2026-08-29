using System;
using System.Collections.Generic;

namespace lab_4_t_1
{
    public class Recipe
    {
        private string recipeName;
        private List<string> Ingredients;
        private string Description;

        // Default Constructor
        public Recipe()
        {
            recipeName = "";
            Ingredients = new List<string>();
            Description = "";
        }

        // Parameterized Constructor
        public Recipe(string name)
        {
            recipeName = name;
            Ingredients = new List<string>();
        }

        // Add Ingredient
        public void AddIngredient(string IngredientName)
        {
            Ingredients.Add(IngredientName);
        }

        public void SetrecipeName(string Name)
        {
            recipeName = Name;
        }

        public string GetrecipeName()
        {
            return recipeName;
        }

        public void SetDescription(string description)
        {
            Description = description;
        }

        public string GetDescription()
        {
            return Description;
        }

        // Display Recipe
        public void DisplayRecipe()
        {
            Console.WriteLine("\n----- Your Recipe -----");
            Console.WriteLine("Recipe: " + recipeName);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Ingredients:");

            foreach (string item in Ingredients)
            {
                Console.WriteLine(" - " + item);
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Name of Recipe: ");
            string name = Console.ReadLine();

            Recipe r = new Recipe(name);

            string choice;

            do
            {
                Console.Write("Add an Ingredient: ");
                string ing = Console.ReadLine();

                r.AddIngredient(ing);

                Console.Write("Do you wish to add ingredient? Y or N: ");
                choice = Console.ReadLine();

            } while (choice == "Y" || choice == "y");

            Console.Write("Add Description: ");
            string desc = Console.ReadLine();

            r.SetDescription(desc);

            r.DisplayRecipe();
        }
    }
}