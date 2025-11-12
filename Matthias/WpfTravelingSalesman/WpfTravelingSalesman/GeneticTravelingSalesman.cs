using System.Diagnostics;
using System.IO;
using WpfTravelingSalesman;


public class Path
{
    public List<Place> places;
    public int fitness;

    public Path(List<Place> places)
    {
        this.places = new List<Place>(places);
        fitness = GeneticTravelingSalesman.getFitness(places);
    }
}
public class GeneticTravelingSalesman
{
    public event Action<List<Place>, int> OnBestPathUpdated;
    private static Random rng = new Random();
    private List<Place> places;
    private List<Place> bestPath;
    private List<Place> worstPath;
    private int populationSize = 100;
    private int counter = 0;
    private const double mutationRate = 0.1;
    private Place startingCity;

    public GeneticTravelingSalesman(List<Place> places, Place startingCity)
    {
        this.places = new List<Place>(places);
        this.startingCity = startingCity;

        if (!places.Contains(startingCity))
            throw new ArgumentException("Starting city must be in the list of places.");
    }

    public List<Place> getBestPath()
    {
        if (bestPath != null) return bestPath;
        throw new Exception("getBestPath() must be called after start()");
    }

    public List<Place> getWorstPath()
    {
        if (worstPath != null) return worstPath;
        throw new Exception("getBestPath() must be called after start()");
    }
    public int getBestFitness()
    {
        if (bestPath != null) return new Path(bestPath).fitness;
        throw new Exception("getBestFitness() must be called after start()");
    }

    public int getWorstFitness()
    {
        if (worstPath != null) return new Path(worstPath).fitness;
        throw new Exception("getBestFitness() must be called after start()");
    }

    public void start()
    {
        bool found = false;
        List<Path> population = generateInitialPopulation(populationSize);
        population = population.OrderBy(p => p.fitness).ToList();
        bestPath = new List<Place>(population[0].places);
        worstPath = new List<Place>(population[population.Count - 1].places);

        while (!found)
        {
            List<Path> newPopulation = new List<Path>();



            while (newPopulation.Count < populationSize)
            {
                Parallel.For(0, populationSize, i =>
                {
                    Path parent1 = tournamentSelection(population);
                    Path parent2 = tournamentSelection(population);
                    Path child = crossover(parent1, parent2);

                    double adaptiveMutationRate = Math.Min(0.3, mutationRate + (counter / 1000.0));
                    if (rng.NextDouble() < adaptiveMutationRate)
                        mutate(child);

                    lock (newPopulation)
                    {
                        newPopulation.Add(child);
                    }
                });
            }

            newPopulation = newPopulation.OrderBy(p => p.fitness).ToList();

            if (new Path(worstPath).fitness < newPopulation[0].fitness)
            {
                worstPath = new List<Place>(newPopulation[0].places);
            }

            if (new Path(bestPath).fitness > newPopulation[0].fitness)
            {
                bestPath = new List<Place>(newPopulation[0].places);
                OnBestPathUpdated?.Invoke(bestPath, getBestFitness());
                counter = 0;
            }
            else
            {
                counter++;
            }

            population = newPopulation;

            Trace.WriteLine($"Best fitness: {population[0].fitness}");
            Trace.WriteLine($"Counter: {counter}");

            if (counter > 1000)
                found = true;
        }

        Trace.WriteLine("Optimal solution found!");
    }

    private List<Path> generateInitialPopulation(int size)
    {
        List<Path> initialPopulation = new List<Path>();

        List<Place> remainingCities = new List<Place>(places);
        remainingCities.Remove(startingCity);

        for (int i = 0; i < size; i++)
        {
            List<Place> shuffledPath = remainingCities.OrderBy(_ => rng.Next()).ToList();
            shuffledPath.Insert(0, startingCity);
            initialPopulation.Add(new Path(shuffledPath));
        }
        return initialPopulation;
    }

    private Path tournamentSelection(List<Path> population)
    {
        int tournamentSize = 5;
        List<Path> tournament = population.OrderBy(_ => rng.Next()).Take(tournamentSize).ToList();
        return tournament.OrderBy(p => p.fitness).First();
    }

    private Path crossover(Path parent1, Path parent2)
    {
        int size = parent1.places.Count;
        List<Place> childPlaces = Enumerable.Repeat<Place>(null, size).ToList();
        childPlaces[0] = startingCity; 

        int start = rng.Next(1, size / 2);
        int end = rng.Next(size / 2, size);

        for (int i = start; i < end; i++)
            childPlaces[i] = parent1.places[i];

        int currentIndex = 1;
        for (int i = 0; i < size; i++)
        {
            if (!childPlaces.Contains(parent2.places[i]) && parent2.places[i] != startingCity)
            {
                while (childPlaces[currentIndex] != null)
                    currentIndex++;

                childPlaces[currentIndex] = parent2.places[i];
            }
        }

        return new Path(childPlaces);
    }

    private void mutate(Path path)
    {
        int index1 = rng.Next(1, path.places.Count); 
        int index2 = rng.Next(1, path.places.Count);

        Place temp = path.places[index1];
        path.places[index1] = path.places[index2];
        path.places[index2] = temp;
    }

    public static int getFitness(List<Place> places)
    {
        int fitness = 0;
        for (int i = 0; i < places.Count - 1; i++)
        {
            fitness += getDistance(places[i], places[i + 1]);
        }
        fitness += getDistance(places[places.Count - 1], places[0]);
        return fitness;
    }

    public static int getDistance(Place a, Place b)
    {
        double lat1 = a.latitude * Math.PI / 180.0;
        double lon1 = a.longitude * Math.PI / 180.0;
        double lat2 = b.latitude * Math.PI / 180.0;
        double lon2 = b.longitude * Math.PI / 180.0;

        double dLat = lat2 - lat1;
        double dLon = lon2 - lon1;

        double haversine = Math.Pow(Math.Sin(dLat / 2), 2) +
                           Math.Cos(lat1) * Math.Cos(lat2) * Math.Pow(Math.Sin(dLon / 2), 2);

        double c = 2 * Math.Atan2(Math.Sqrt(haversine), Math.Sqrt(1 - haversine));

        double EarthRadiusKm = 6371.0;
        return (int)(EarthRadiusKm * c);
    }
}
