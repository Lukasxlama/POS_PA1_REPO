using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LINQtoCSV;

namespace WPF_Einkaufslistengenerator
{
    public class Product
    {
        [CsvColumn(Name = "Group", FieldIndex = 1)]
        public string Group { get; set; }

        [CsvColumn(Name = "Product", FieldIndex = 2)]
        public string ProductName { get; set; }
    }


    public class CsvReader
    {
        public static List<Product> LoadProducts(string filePath)
        {
            var csvFileDescription = new CsvFileDescription
            {
                FirstLineHasColumnNames = false,
                SeparatorChar = ';',
                EnforceCsvColumnAttribute = true  
            };

            var csvContext = new CsvContext();
            return csvContext.Read<Product>(filePath, csvFileDescription).ToList();
        }
    }
}

