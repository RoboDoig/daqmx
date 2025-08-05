using OpenCV.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NationalInstruments.DAQmx;
using Bonsai.DAQmx;

namespace Bonsai.DAQmx
{
    public class AnalogInputChannelMappper : Source<Mat>
    {
        public string SignalSource { get; set; } = string.Empty;
        public double SampleRate { get; set; } = 9000;
        public SampleClockActiveEdge ActiveEdge { get; set; } = SampleClockActiveEdge.Rising;
        public SampleQuantityMode SampleMode { get; set; } = SampleQuantityMode.ContinuousSamples;
        public int BufferSize { get; set; } = 1000;
        public int? SamplesPerChannel { get; set; }

        public List<string> Channels { get; set; }
        public AITerminalConfiguration TerminalConfiguration { get; set; } = AITerminalConfiguration.Differential;
        public AIVoltageUnits VoltageUnits { get; set; } = AIVoltageUnits.Volts;
        public double MinimumValue { get; set; } = -10;
        public double MaximumValue { get; set; } = 10;

        public AnalogInput CreateAnalogInput()
        {
            var analogInput = new AnalogInput();
            analogInput.SignalSource = SignalSource;
            analogInput.SampleRate = SampleRate;
            analogInput.ActiveEdge = ActiveEdge;
            analogInput.SampleMode = SampleMode;
            analogInput.BufferSize = BufferSize;
            analogInput.SamplesPerChannel = SamplesPerChannel;

            analogInput.Channels.Add(new AnalogInputChannelConfiguration
            {
                PhysicalChannel = String.Join(", ", Channels),
                TerminalConfiguration = TerminalConfiguration,
                VoltageUnits = VoltageUnits,
                MinimumValue = MinimumValue,
                MaximumValue = MaximumValue
            });

            return analogInput;
        }

        public override IObservable<Mat> Generate()
        {
            return CreateAnalogInput().Generate();
        }
    }
}
