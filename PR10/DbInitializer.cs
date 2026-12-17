using System.Collections.Generic;
using System.Linq;
using PCBuilder.Models;

namespace PCBuilder
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext ctx)
        {
            ctx.Database.EnsureCreated();
            if (ctx.ComponentTypes.Any()) return;

            ctx.ComponentTypes.AddRange(new List<ComponentType>
            {
                new ComponentType{ Name="Процессор" },
                new ComponentType{ Name="Материнская плата" },
                new ComponentType{ Name="Кулер" },
                new ComponentType{ Name="Оперативная память" },
                new ComponentType{ Name="Видеокарта" },
                new ComponentType{ Name="Блок питания" },
                new ComponentType{ Name="Корпус" },
                new ComponentType{ Name="Накопитель" },
            });
            ctx.SaveChanges();

            ctx.Components.AddRange(new List<Component>
            {
                new Component{ Name="Intel Core i5-12400F", ComponentTypeId=1, Manufacturer="Intel", Price=15000, Socket="LGA1700", Characteristics="6 ядер, 12 потоков" },
                new Component{ Name="Intel Core i7-12700K", ComponentTypeId=1, Manufacturer="Intel", Price=28000, Socket="LGA1700", Characteristics="12 ядер, 20 потоков" },
                new Component{ Name="AMD Ryzen 5 5600X",    ComponentTypeId=1, Manufacturer="AMD",   Price=18000, Socket="AM4",    Characteristics="6 ядер, 12 потоков" },
                new Component{ Name="AMD Ryzen 7 5800X",    ComponentTypeId=1, Manufacturer="AMD",   Price=25000, Socket="AM4",    Characteristics="8 ядер, 16 потоков" },
                new Component{ Name="ASUS ROG STRIX B660-F",  ComponentTypeId=2, Manufacturer="ASUS",    Price=18000, Socket="LGA1700", FormFactor="ATX",       RamType="DDR4" },
                new Component{ Name="MSI MAG B550 TOMAHAWK",  ComponentTypeId=2, Manufacturer="MSI",     Price=14000, Socket="AM4",     FormFactor="ATX",       RamType="DDR4" },
                new Component{ Name="Gigabyte B660M DS3H",    ComponentTypeId=2, Manufacturer="Gigabyte",Price=9000,  Socket="LGA1700", FormFactor="Micro-ATX", RamType="DDR4" },
                new Component{ Name="ASRock B550M Pro4",      ComponentTypeId=2, Manufacturer="ASRock",  Price=8500,  Socket="AM4",     FormFactor="Micro-ATX", RamType="DDR4" },
                new Component{ Name="DeepCool AK400",        ComponentTypeId=3, Manufacturer="DeepCool",    Price=3500, Socket="LGA1700/AM4", Characteristics="до 220W TDP" },
                new Component{ Name="Noctua NH-D15",         ComponentTypeId=3, Manufacturer="Noctua",      Price=9000, Socket="LGA1700/AM4", Characteristics="до 250W TDP" },
                new Component{ Name="CM Hyper 212",          ComponentTypeId=3, Manufacturer="Cooler Master",Price=2800, Socket="LGA1700/AM4", Characteristics="до 150W TDP" },
                new Component{ Name="Kingston Fury 16GB DDR4-3200", ComponentTypeId=4, Manufacturer="Kingston",Price=5500,  RamType="DDR4", Characteristics="2x8GB" },
                new Component{ Name="Corsair Vengeance 32GB DDR4-3600", ComponentTypeId=4, Manufacturer="Corsair",Price=11000, RamType="DDR4", Characteristics="2x16GB" },
                new Component{ Name="G.Skill Trident Z5 32GB DDR5-6000", ComponentTypeId=4, Manufacturer="G.Skill",Price=15000, RamType="DDR5", Characteristics="2x16GB" },
                new Component{ Name="NVIDIA RTX 3060 12GB", ComponentTypeId=5, Manufacturer="NVIDIA",Price=35000, PowerConsumption=170, Characteristics="12GB GDDR6" },
                new Component{ Name="NVIDIA RTX 4070 12GB", ComponentTypeId=5, Manufacturer="NVIDIA",Price=65000, PowerConsumption=200, Characteristics="12GB GDDR6X" },
                new Component{ Name="AMD RX 6700 XT 12GB",  ComponentTypeId=5, Manufacturer="AMD",   Price=40000, PowerConsumption=230, Characteristics="12GB GDDR6" },
                new Component{ Name="AMD RX 7800 XT 16GB",  ComponentTypeId=5, Manufacturer="AMD",   Price=55000, PowerConsumption=263, Characteristics="16GB GDDR6" },
                new Component{ Name="Corsair RM750 750W",   ComponentTypeId=6, Manufacturer="Corsair", Price=10000, PsuPower=750,  Characteristics="80+ Gold" },
                new Component{ Name="Seasonic GX-850 850W", ComponentTypeId=6, Manufacturer="Seasonic",Price=13000, PsuPower=850,  Characteristics="80+ Gold" },
                new Component{ Name="be quiet! PP11 600W",  ComponentTypeId=6, Manufacturer="be quiet!",Price=7000, PsuPower=600,  Characteristics="80+ Silver" },
                new Component{ Name="EVGA SuperNOVA 1000W", ComponentTypeId=6, Manufacturer="EVGA",    Price=16000, PsuPower=1000, Characteristics="80+ Gold" },
                new Component{ Name="NZXT H510",            ComponentTypeId=7, Manufacturer="NZXT",         Price=7500,  FormFactor="ATX" },
                new Component{ Name="Fractal Meshify C",    ComponentTypeId=7, Manufacturer="Fractal Design",Price=9500, FormFactor="ATX" },
                new Component{ Name="CM MasterBox Q300L",   ComponentTypeId=7, Manufacturer="Cooler Master",Price=4500,  FormFactor="Micro-ATX" },
                new Component{ Name="Lian Li O11 Dynamic",  ComponentTypeId=7, Manufacturer="Lian Li",      Price=14000, FormFactor="ATX" },
                new Component{ Name="Samsung 970 EVO Plus 1TB", ComponentTypeId=8, Manufacturer="Samsung",Price=8000, Characteristics="NVMe M.2" },
                new Component{ Name="WD Blue SN570 500GB",      ComponentTypeId=8, Manufacturer="WD",     Price=4500, Characteristics="NVMe M.2" },
                new Component{ Name="Seagate Barracuda 2TB",    ComponentTypeId=8, Manufacturer="Seagate",Price=5000, Characteristics="SATA HDD" },
            });
            ctx.SaveChanges();
        }
    }
}