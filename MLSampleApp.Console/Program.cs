using MLSampleApp_Console;

// Prompt user for input values

// Bulild the input model from values
PredictiveModel.ModelInput modelInput = new()
{
    UDI = 2F,
    Product_ID = @"L47181",
    Air_temperature = 298.2F,
    Process_temperature = 308.7F,
    Rotational_speed = 1408F,
    Torque = 43.3F,
    Tool_wear = 3F,
};

Console.WriteLine("Comparing actual Machine_failer with predicted Machine_failer from sample data...");

// Passing input value into predictive model
var scoreWithLabel = PredictiveModel.PredictAllLabels(modelInput);

Console.WriteLine($"{"Class",-40}{"Score",-20}");
Console.WriteLine($"{"-----",-40}{"-----",-20}");

foreach (var score in scoreWithLabel)
{
    Console.WriteLine($"{score.Key, -40}{score.Value, -20}");
}
Console.WriteLine($"{"-----",-40}{"-----",-20}");

var modelOutput = PredictiveModel.Predict(modelInput);
Console.WriteLine($"Single Prediction Result");
Console.WriteLine($"UDI: {modelOutput.UDI}");
Console.WriteLine($"Product_ID: {modelOutput.Product_ID}");
Console.WriteLine($"Air_temperature: {modelOutput.Air_temperature}");
Console.WriteLine($"Process_temperature: {modelOutput.Process_temperature}");
Console.WriteLine($"Rotation_speed: {modelOutput.Rotational_speed}");
Console.WriteLine($"Torque: {modelOutput.Torque}");
Console.WriteLine($"Tool_wear: {modelOutput.Tool_wear}");
Console.WriteLine($"Machine_failure: {modelOutput.Machine_failure}");

Console.WriteLine("============ End of process, hit any key to finish =================");