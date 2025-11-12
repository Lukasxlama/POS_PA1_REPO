using System;
using System.Collections.Generic;
using System.Formats.Tar;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Collections;
using System.Diagnostics.Metrics;
using System.Diagnostics.CodeAnalysis;

namespace NQueensGenetic
{
    internal class GeneticAlgo
    {
        private static readonly Random random = new Random();

        private int maxFitness;

        public int[] foundGnome;

        private static int[] GenerateRandomGnome(int len)
        {
            int[] gnome = new int[len];
            for (int i = 0; i < len; i++)
            {
                gnome[i] = random.Next(1, len + 1);
            }
            return gnome;
        }

        public double probability(int[] gnome) {
            int fitness = getFitness(gnome);
            double tempProbability = (double) fitness / maxFitness;
            return tempProbability;
        }

        public static int[] RandomPick(List<int[]> population, double[] probabilities)
        {
            double total = probabilities.Sum();
            double r = random.NextDouble() * total;
            double upto = 0;

            for (int i = 0; i < population.Count; i++)
            {
                upto += probabilities[i];
                if (upto >= r)
                {
                    return population[i];
                }
            }

            throw new InvalidOperationException("Shouldn't get here");
        }


        public int getFitness(int[] genome)
        {

            int horizontal_collisions = genome.Sum(queen => genome.Count(q => q == queen) - 1) / 2;
            int diagonal_collisions = 0;

            int n = genome.Length;
            int[] left_diagonal = new int[2 * n];
            int[] right_diagonal = new int[2 * n];
            for (int i = 0; i < n; i++)
            {
                left_diagonal[i + genome[i] - 1] += 1;
                right_diagonal[genome.Length - i + genome[i] - 2] += 1;
            }

            diagonal_collisions = 0;

            
            for (int i = 0; i < 2 * n - 1; i++)
            {
                int counter = 0;
                if (left_diagonal[i] > 1) {
                    counter += left_diagonal[i] - 1;
                }
                if (right_diagonal[i] > 1) { 
                    counter += right_diagonal[i] - 1;
                }

                diagonal_collisions += counter / (n - Math.Abs(i - n + 1));
            }

            int fitness = maxFitness - (horizontal_collisions + diagonal_collisions);
            return fitness;
        }

        public static int[] Reproduce(int[] x, int[] y)
        {
            int n = x.Length;
            int c = random.Next(0, n); 
            int[] offspring = new int[n];

            Array.Copy(x, 0, offspring, 0, c);
            Array.Copy(y, c, offspring, c, n - c); 

            return offspring;
        }

        public static int[] Mutate(int[] gnome)
        {
            int index = random.Next(0, gnome.Length);
            int new_val = random.Next(1, gnome.Length + 1);
            gnome[index] = new_val;
            return gnome;
        }


        private List<int[]> geneticQueen(List<int[]> population) {
            double mutation_probability = 0.03;
            List<int[]> new_population = new List<int[]>();
            double[] probabilities = new double[population.Count];
            for (int i = 0; i < population.Count; i++) {
                double temp_probability = probability(population[i]);
                probabilities[i] = temp_probability;
            }



            for (int i = 0; i < population.Count; i++) {

                int[] x = RandomPick(population, probabilities);
                int[] y = RandomPick(population, probabilities);
                int[] child = Reproduce(x, y);
                if (random.NextDouble() < mutation_probability) {
                    child = Mutate(child);
                }
                Debug.WriteLine("Gnome: [" + string.Join(", ", child) + "] Fitness: " + getFitness(child));
                new_population.Add(child);
                if (getFitness(child) == maxFitness) { break; }
                }
            return new_population;
        }

        public GeneticAlgo(int nq)
        {
            maxFitness = (nq * (nq - 1)) / 2;
            List<int[]> population = new List<int[]>();
            for (int i = 0; i < 10; i++)
            {
                population.Add(GenerateRandomGnome(nq));
            }

            int generation = 1;
            population.Sort((a, b) => getFitness(a).CompareTo(getFitness(b)));

            int[] bestFound = population[0];

            while (getFitness(bestFound) != maxFitness)
            {
                Debug.WriteLine("Generation: " + generation);
                population = geneticQueen(population);
                generation += 1;

                foreach (int[] individual in population)
                {
                    if (getFitness(individual) > getFitness(bestFound))
                    {
                        bestFound = individual;
                    }
                }
            }

            foundGnome = bestFound;

            Debug.WriteLine("Solution found in generation " + generation);
            Debug.WriteLine("Fitness: " + getFitness(bestFound));
        }
    }
}
