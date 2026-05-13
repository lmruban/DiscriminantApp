using System;

//Разработать класс по расчету дискриминанта. Дискриминант
//рассчитывается по стандартной формуле. Обработать 4 тестовых сценария
//(минимум) DiscrimException, проверяющий грамотный расчет исходя из разных
//данных переменных.


namespace DiscriminantLibrary
{
    // Класс для расчета дискриминанта квадратного уравнения
    public class DiscriminantClass
    {
        public double Calculate(double a, double b, double c)
        {
            // Если a = 0, это уже не квадратное уравнение
            // Поэтому выбрасываем исключение DiscrimException
            if (a == 0)
                throw new Exception("DiscrimException");

            
            return b * b - 4 * a * c;
        }
    }
}