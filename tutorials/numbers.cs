// 円の面積の計算
CalculateCircle();
double CalculateCircle()
{
    double radius = 2.50;
    double circleArea = radius * radius * Math.PI;

    Console.WriteLine(circleArea);
    return circleArea;
}