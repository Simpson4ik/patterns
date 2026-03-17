using System;
using System.Collections.Generic;
using System.Text;

namespace Lab02_Patterns.Task5_Builder
{
    public class Director
    {
        public void ConstructRobotSlayerHero(HeroBuilder builder)
        {
            builder.SetName("П. Волтер")
                   .SetHeight(185)
                   .SetBuild("Спортивна")
                   .SetHairColor("Темне")
                   .SetEyeColor("Карі")
                   .SetClothing("Захисна жилетка, важкі черевики")
                   .AddInventory("Важкий кулемет")
                   .AddInventory("Гайковий ключ")
                   .AddInventory("Пиво для відновлення здоров'я");

                   builder.AddGoodDeed("Врятував місто від навали механічних павуків")
                   .AddGoodDeed("Знищив головний конвеєр ворогів");
        }

        public void ConstructRobotOverlord(EnemyBuilder builder)
        {
            builder.SetName("Залізний Тиран 3000")
                   .SetHeight(350)
                   .SetBuild("Величезна металева броня")
                   .SetHairColor("Відсутнє")
                   .SetEyeColor("Червоні лазерні сенсори")
                   .SetClothing("Титанові пластини")
                   .AddInventory("Вбудовані циркулярні пили")
                   .AddInventory("Ракетниця");

                   builder.AddEvilDeed("Організував робо-апокаліпсис")
                   .AddEvilDeed("Викрав усі запаси гайок у місті");
        }
    }
}
