// SharpOnvif
// Copyright (C) 2026 Lukas Volf
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in
// all copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

using System.Text;
using System.Xml;
using SharpOnvifCommon.Onvif;
using SharpOnvifCommon.Xml;

namespace SharpOnvif.Tests
{
    /// <summary>
    /// An optional attribute typed as a list of non-string items (tt:IntList, tt:FloatList, a list
    /// of QNames) that was left null. It must be left out of the document, as a null string list
    /// already is; projecting its items first used to throw ArgumentNullException instead (#84).
    /// </summary>
    [TestClass]
    public sealed class TestWritingOmittedListAttributes
    {
        private const string Tt = "http://www.onvif.org/ver10/schema";

        private static string Write(XmlContract value)
        {
            var text = new StringBuilder();
            using (XmlWriter writer = XmlWriter.Create(text, new XmlWriterSettings { OmitXmlDeclaration = true }))
            {
                new OnvifXmlWriter(writer).WriteElement(Tt, "Options", value, null, null);
            }
            return text.ToString();
        }

        [TestMethod]
        public void LeavesOutAnOmittedIntList()
        {
            string xml = Write(new PTZConfigurationOptions());
            Assert.IsFalse(xml.Contains("PTZRamps"), xml);
        }

        [TestMethod]
        public void LeavesOutOmittedIntAndFloatLists()
        {
            string xml = Write(new VideoEncoder2ConfigurationOptions());
            Assert.IsFalse(xml.Contains("GovLengthRange"), xml);
            Assert.IsFalse(xml.Contains("FrameRatesSupported"), xml);
        }

        [TestMethod]
        public void LeavesOutAnOmittedQualifiedNameList()
        {
            string xml = Write(new TopicType { name = "t" });
            Assert.IsFalse(xml.Contains("messageTypes"), xml);
            Assert.IsTrue(xml.Contains("name=\"t\""), xml);
        }

        [TestMethod]
        public void StillWritesAListThatIsThere()
        {
            string xml = Write(new PTZConfigurationOptions { PTZRamps = new[] { 1, 2, 3 } });
            Assert.IsTrue(xml.Contains("PTZRamps=\"1 2 3\""), xml);
        }
    }
}
