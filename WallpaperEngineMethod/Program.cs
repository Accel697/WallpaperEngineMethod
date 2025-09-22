using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WallpaperEngineMethod
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }

        public string GetQuantityMaterial(int quantityProduct, decimal requiredAmoundMaterial, decimal percentDefective, decimal quantityWarehouse)
        {
            if (quantityProduct > 0)
            {
                decimal quantityMaterial = 0;

                quantityMaterial += requiredAmoundMaterial * decimal.Parse(quantityProduct.ToString());
                quantityMaterial += quantityMaterial * percentDefective;
                quantityMaterial -= quantityWarehouse;

                return $"Количество необходимого материала: {quantityMaterial: 0.00}";
            }
            else
            {
                return "Количество необходимого материала: -1";
            }
        }
    }
}
