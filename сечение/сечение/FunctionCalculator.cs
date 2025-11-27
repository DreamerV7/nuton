using System;
using NCalc;

namespace GoldenSectionMethod
{
    public class FunctionCalculator
    {
        public double CalculateFunction(double x, string functionText)
        {
            try
            {
               
                string processedFunction = functionText.Replace("^", "**");
                
                Expression expression = new Expression(processedFunction);
                expression.Parameters["x"] = x;

             
                expression.EvaluateFunction += (name, args) => {
                    try
                    {
                        if (name == "sqrt")
                            args.Result = Math.Sqrt(Convert.ToDouble(args.Parameters[0].Evaluate()));
                        else if (name == "sin")
                            args.Result = Math.Sin(Convert.ToDouble(args.Parameters[0].Evaluate()));
                        else if (name == "cos")
                            args.Result = Math.Cos(Convert.ToDouble(args.Parameters[0].Evaluate()));
                        else if (name == "tan")
                            args.Result = Math.Tan(Convert.ToDouble(args.Parameters[0].Evaluate()));
                        else if (name == "log" || name == "ln")
                            args.Result = Math.Log(Convert.ToDouble(args.Parameters[0].Evaluate()));
                        else if (name == "exp")
                            args.Result = Math.Exp(Convert.ToDouble(args.Parameters[0].Evaluate()));
                        else if (name == "abs")
                            args.Result = Math.Abs(Convert.ToDouble(args.Parameters[0].Evaluate()));
                        else if (name == "pow")
                        {
                            double baseValue = Convert.ToDouble(args.Parameters[0].Evaluate());
                            double exponent = Convert.ToDouble(args.Parameters[1].Evaluate());
                            args.Result = Math.Pow(baseValue, exponent);
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new ArgumentException($"Ошибка в функции {name}: {ex.Message}");
                    }
                };

                
                expression.EvaluateParameter += (name, args) => {
                    if (name == "pi")
                        args.Result = Math.PI;
                    else if (name == "e")
                        args.Result = Math.E;
                };

                var result = expression.Evaluate();
                return Convert.ToDouble(result);
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Ошибка в функции '{functionText}': {ex.Message}");
            }
        }

        public bool IsFunctionValid(string functionText, double testValue = 1.0)
        {
            try
            {
                CalculateFunction(testValue, functionText);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}