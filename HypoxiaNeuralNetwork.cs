using System;

namespace Alprogcitra1.ML
{
    public class HypoxiaNeuralNetwork
    {
        private readonly int _inputSize = 2; // [Normalized SpO2, Normalized BPM]
        private readonly int _hiddenSize = 4;
        private readonly int _outputSize = 3; // [Aman, Waspada, Bahaya]

        private readonly double[,] _weightsIH; // Weights Input -> Hidden
        private readonly double[] _biasH;      // Biases Hidden
        private readonly double[,] _weightsHO; // Weights Hidden -> Output
        private readonly double[] _biasO;      // Biases Output

        private readonly Random _random = new Random(42); // Seeded for reproducibility

        public HypoxiaNeuralNetwork()
        {
            _weightsIH = new double[_inputSize, _hiddenSize];
            _biasH = new double[_hiddenSize];
            _weightsHO = new double[_hiddenSize, _outputSize];
            _biasO = new double[_outputSize];

            InitializeWeights();
            TrainDefaultDataset();
        }

        private void InitializeWeights()
        {
            // Initialize with small random values (-0.5 to 0.5)
            for (int i = 0; i < _inputSize; i++)
                for (int j = 0; j < _hiddenSize; j++)
                    _weightsIH[i, j] = _random.NextDouble() - 0.5;

            for (int i = 0; i < _hiddenSize; i++)
            {
                _biasH[i] = _random.NextDouble() - 0.5;
                for (int j = 0; j < _outputSize; j++)
                    _weightsHO[i, j] = _random.NextDouble() - 0.5;
            }

            for (int i = 0; i < _outputSize; i++)
                _biasO[i] = _random.NextDouble() - 0.5;
        }

        private double Sigmoid(double x)
        {
            return 1.0 / (1.0 + Math.Exp(-x));
        }

        private double SigmoidDerivative(double y)
        {
            // y is already the sigmoid output: y = Sigmoid(x)
            return y * (1.0 - y);
        }

        private double[] Softmax(double[] o)
        {
            double[] exp = new double[o.Length];
            double sum = 0.0;
            for (int i = 0; i < o.Length; i++)
            {
                exp[i] = Math.Exp(o[i]);
                sum += exp[i];
            }
            // Avoid division by zero
            if (sum == 0.0) sum = 1.0;
            for (int i = 0; i < o.Length; i++)
            {
                exp[i] /= sum;
            }
            return exp;
        }

        /// <summary>
        /// Normalize inputs into the range [0.0, 1.0]
        /// </summary>
        public double[] NormalizeInputs(double spO2, double bpm)
        {
            // SpO2: normal is 95-100, critical < 95. We map: (100 - SpO2) / 15.0
            // If SpO2 = 100 -> 0.0. If SpO2 = 85 -> 1.0. Clamp between [0, 1]
            double normSpO2 = (100.0 - spO2) / 15.0;
            normSpO2 = Math.Max(0.0, Math.Min(1.0, normSpO2));

            // BPM: Normal is 60-100. Fast > 100, Slow < 60. We map: (BPM - 50) / 100.0
            // If BPM = 50 -> 0.0. If BPM = 150 -> 1.0. Clamp between [0, 1]
            double normBpm = (bpm - 50.0) / 100.0;
            normBpm = Math.Max(0.0, Math.Min(1.0, normBpm));

            return new double[] { normSpO2, normBpm };
        }

        public double[] FeedForward(double[] inputs, out double[] hiddenOutputs)
        {
            hiddenOutputs = new double[_hiddenSize];
            
            // Calculate Hidden Layer Outputs
            for (int j = 0; j < _hiddenSize; j++)
            {
                double sum = _biasH[j];
                for (int i = 0; i < _inputSize; i++)
                {
                    sum += inputs[i] * _weightsIH[i, j];
                }
                hiddenOutputs[j] = Sigmoid(sum);
            }

            // Calculate Output Layer (before Softmax)
            double[] preSoftmax = new double[_outputSize];
            for (int k = 0; k < _outputSize; k++)
            {
                double sum = _biasO[k];
                for (int j = 0; j < _hiddenSize; j++)
                {
                    sum += hiddenOutputs[j] * _weightsHO[j, k];
                }
                preSoftmax[k] = sum;
            }

            return Softmax(preSoftmax);
        }

        public void Backpropagation(double[] inputs, double[] targets, double learningRate)
        {
            // 1. Feedforward
            double[] outputs = FeedForward(inputs, out double[] hiddenOutputs);

            // 2. Output layer errors & gradients (using cross-entropy derivative with Softmax)
            // Error gradient dE/dNetO = Output - Target
            double[] dEdNetO = new double[_outputSize];
            for (int k = 0; k < _outputSize; k++)
            {
                dEdNetO[k] = outputs[k] - targets[k];
            }

            // 3. Hidden layer errors & gradients
            double[] dEdNetH = new double[_hiddenSize];
            for (int j = 0; j < _hiddenSize; j++)
            {
                double error = 0.0;
                for (int k = 0; k < _outputSize; k++)
                {
                    error += dEdNetO[k] * _weightsHO[j, k];
                }
                dEdNetH[j] = error * SigmoidDerivative(hiddenOutputs[j]);
            }

            // 4. Update Hidden -> Output Weights and Biases
            for (int k = 0; k < _outputSize; k++)
            {
                _biasO[k] -= learningRate * dEdNetO[k];
                for (int j = 0; j < _hiddenSize; j++)
                {
                    _weightsHO[j, k] -= learningRate * dEdNetO[k] * hiddenOutputs[j];
                }
            }

            // 5. Update Input -> Hidden Weights and Biases
            for (int j = 0; j < _hiddenSize; j++)
            {
                _biasH[j] -= learningRate * dEdNetH[j];
                for (int i = 0; i < _inputSize; i++)
                {
                    _weightsIH[i, j] -= learningRate * dEdNetH[j] * inputs[i];
                }
            }
        }

        public void Train(double[][] inputs, double[][] targets, int epochs, double learningRate)
        {
            for (int epoch = 0; epoch < epochs; epoch++)
            {
                for (int i = 0; i < inputs.Length; i++)
                {
                    Backpropagation(inputs[i], targets[i], learningRate);
                }
            }
        }

        /// <summary>
        /// Predicts the hypoxia risk level.
        /// </summary>
        /// <returns>A tuple containing the predicted string and the probability vector.</returns>
        public (string Risk, double[] Probabilities) Predict(int spO2, int bpm)
        {
            double[] inputs = NormalizeInputs(spO2, bpm);
            double[] outputs = FeedForward(inputs, out _);

            // Output mapping:
            // Index 0: Safe (Aman)
            // Index 1: Warning (Waspada)
            // Index 2: Danger (Bahaya)
            
            int maxIndex = 0;
            double maxVal = outputs[0];
            for (int i = 1; i < outputs.Length; i++)
            {
                if (outputs[i] > maxVal)
                {
                    maxVal = outputs[i];
                    maxIndex = i;
                }
            }

            string risk = maxIndex switch
            {
                0 => "Aman",
                1 => "Waspada",
                2 => "Bahaya",
                _ => "Aman"
            };

            return (risk, outputs);
        }

        private void TrainDefaultDataset()
        {
            // Seed a standard training set of physiological conditions
            // Format: [SpO2, BPM]
            double[][] trainInputs = new double[][]
            {
                NormalizeInputs(98, 72),  // Aman
                NormalizeInputs(97, 65),  // Aman
                NormalizeInputs(99, 80),  // Aman
                
                NormalizeInputs(94, 85),  // Waspada (SpO2 slightly low)
                NormalizeInputs(96, 110), // Waspada (Tachycardia but normal SpO2)
                NormalizeInputs(95, 55),  // Waspada (Bradycardia but normal SpO2)
                
                NormalizeInputs(91, 105), // Bahaya (Hypoxia + high heart rate)
                NormalizeInputs(88, 120), // Bahaya (Severe Hypoxia + high heart rate)
                NormalizeInputs(93, 50),  // Bahaya (Hypoxia + low heart rate)
                NormalizeInputs(85, 95)   // Bahaya (Very severe hypoxia)
            };

            // Targets: [Aman, Waspada, Bahaya]
            double[][] trainTargets = new double[][]
            {
                new double[] { 1, 0, 0 },
                new double[] { 1, 0, 0 },
                new double[] { 1, 0, 0 },
                
                new double[] { 0, 1, 0 },
                new double[] { 0, 1, 0 },
                new double[] { 0, 1, 0 },
                
                new double[] { 0, 0, 1 },
                new double[] { 0, 0, 1 },
                new double[] { 0, 0, 1 },
                new double[] { 0, 0, 1 }
            };

            // Train network with 1500 epochs
            Train(trainInputs, trainTargets, 1500, 0.1);
        }
    }
}
