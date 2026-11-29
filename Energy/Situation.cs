using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace Energy {
    internal class Situation {
        private const string cFileName = "Situatie.xml";
        private const int cCurrentVersion = 1;

        private string mName;
        private bool mBusiness;
        private int mBatteryCap;
        private int mEfficiencyCharge;
        private int mEfficiencyDischarge;
        private Battery mBattery;
        private string mConnectionLabel;
        private string mProviderLabel;
        private bool mChanged;

        internal string xName {
            get {
                return mName;
            }
        }

        internal bool xBusiness {
            get {
                return mBusiness;
            }
            set {
                if (mBusiness != value) {
                    mBusiness = value;
                    mChanged = true;
                }
            }
        }

        internal Battery xBattery {
            get {
                return mBattery;
            }
        }

        internal int xBatteryCap {
            //get {
            //    return mBatteryCap;
            //}
            set {
                if (mBatteryCap != value) {
                    mBatteryCap = value;
                    mBattery = new Battery(mBatteryCap, mEfficiencyCharge, mEfficiencyDischarge);
                    mChanged = true;
                }
            }
        }

        internal int xEfficiencyCharge {
            set {
                if (mEfficiencyCharge != value) {
                    mEfficiencyCharge = value;
                    mBattery = new Battery(mBatteryCap, mEfficiencyCharge, mEfficiencyDischarge);
                    mChanged = true;
                }
            }
        }

        internal int xEfficiencyDischarge {
            set {
                if (mEfficiencyDischarge != value) {
                    mEfficiencyDischarge = value;
                    mBattery = new Battery(mBatteryCap, mEfficiencyCharge, mEfficiencyDischarge);
                    mChanged = true;
                }
            }
        }

        internal string xConnectionLabel {
            get {
                return mConnectionLabel;
            }
            set {
                if (!string.IsNullOrEmpty(value)) {
                    if (mConnectionLabel != value) {
                        mConnectionLabel = value;
                        mConnectionLabel = value;
                        mChanged = true;
                    }
                }
            }
        }

        internal string xProviderLabel {
            get {
                return mProviderLabel;
            }
            set {
                if (!string.IsNullOrEmpty(value)) {
                    if (mProviderLabel != value) {
                        mProviderLabel = value;
                        mChanged = true;
                    }
                }
            }
        }

        internal Situation(string pName, bool pCreate = false) {
            mName = pName;
            mBusiness = false;
            mBatteryCap = 0;
            mEfficiencyCharge = 95;
            mEfficiencyDischarge = 95;
            mConnectionLabel = "";
            mProviderLabel = "";
            mChanged = pCreate;
            sLoadSituation();
            mBattery = new Battery(mBatteryCap, mEfficiencyCharge, mEfficiencyDischarge);
        }

        internal Situation() {
            mName = "";
            mBusiness = false;
            mBatteryCap = 0;
            mEfficiencyCharge = 95;
            mEfficiencyDischarge = 95;
            mConnectionLabel = "";
            mProviderLabel = "";
            mChanged = false;
            mBattery = new Battery(mBatteryCap, mEfficiencyCharge, mEfficiencyDischarge);
        }

        private void sLoadSituation() {
            DirectoryInfo lDir;
            XmlDocument lDoc;
            XmlElement? lRoot;
            XmlNode? lElement;
            string lFileName;
            int lVersion;
            int lTemp;

            lDir = new DirectoryInfo(Path.Combine(Parameters.GetInstance.xDataDir, mName));
            if (!lDir.Exists) {
                lDir.Create();
            }
            lFileName = Path.Combine(Parameters.GetInstance.xDataDir, mName, cFileName);
            if (File.Exists(lFileName)) {
                lDoc = new XmlDocument();
                lDoc.Load(lFileName);
                lRoot = lDoc.DocumentElement;
                if (lRoot != null) {
                    lElement = lRoot.GetAttributeNode("Versie");
                    if (lElement != null) {
                        if (!int.TryParse(lElement.InnerText, out lVersion)) {
                            lVersion = 0;
                        }
                    }
                    foreach (XmlNode bNode in lRoot.ChildNodes) {
                        if (bNode.NodeType != XmlNodeType.Comment) {
                            switch (bNode.Name) {
                                case "Naam": {
                                        mName = bNode.InnerText;
                                        break;
                                    }
                                case "Zakelijk": {
                                        mBusiness = bool.Parse(bNode.InnerText);
                                        break;
                                    }
                                case "Batterij": {
                                        foreach (XmlNode bChildNode in bNode.ChildNodes) {
                                            switch (bChildNode.Name) {
                                                case "Capaciteit": {
                                                        if (int.TryParse(bChildNode.InnerText, out lTemp)) {
                                                            mBatteryCap = lTemp;
                                                        }
                                                        break;
                                                    }
                                                case "EffLaden": {
                                                        if (int.TryParse(bChildNode.InnerText, out lTemp)) {
                                                            mEfficiencyCharge = lTemp;
                                                        }
                                                        break;
                                                    }
                                                case "EffOntladen": {
                                                        if (int.TryParse(bChildNode.InnerText, out lTemp)) {
                                                            mEfficiencyDischarge = lTemp;
                                                        }
                                                        break;
                                                    }
                                            }
                                        }
                                        break;
                                    }
                                case "Aansluiting": {
                                        mConnectionLabel = bNode.InnerText;
                                        break;
                                    }
                                case "Contract": {
                                        mProviderLabel = bNode.InnerText;
                                        break;
                                    }
                            }
                        }
                    }
                }
            }
        }

        internal void xSaveSituation() {
            XmlDocument lDoc;
            XmlElement lRoot;
            XmlElement lBattery;
            XmlElement lEntry;
            XmlText lText;
            XmlAttribute lAttribute;

            if (mChanged && !string.IsNullOrEmpty(mName)) {
                lDoc = new XmlDocument();
                lRoot = lDoc.CreateElement("Situatie");
                lDoc.AppendChild(lRoot);
                lAttribute = lDoc.CreateAttribute("Versie");
                lAttribute.Value = cCurrentVersion.ToString();
                lRoot.Attributes.Append(lAttribute);

                lEntry = lDoc.CreateElement("Naam");
                lRoot.AppendChild(lEntry);
                lText = lDoc.CreateTextNode(mName);
                lEntry.AppendChild(lText);

                lEntry = lDoc.CreateElement("Zakelijk");
                lRoot.AppendChild(lEntry);
                lText = lDoc.CreateTextNode(mBusiness.ToString());
                lEntry.AppendChild(lText);

                lBattery = lDoc.CreateElement("Batterij");
                lRoot.AppendChild(lBattery);

                lEntry = lDoc.CreateElement("Capaciteit");
                lBattery.AppendChild(lEntry);
                lText = lDoc.CreateTextNode(mBattery.xCapacity.ToString());
                lEntry.AppendChild(lText);

                lEntry = lDoc.CreateElement("EffLaden");
                lBattery.AppendChild(lEntry);
                lText = lDoc.CreateTextNode(mBattery.xEfficiencyCharge.ToString());
                lEntry.AppendChild(lText);

                lEntry = lDoc.CreateElement("EffOntladen");
                lBattery.AppendChild(lEntry);
                lText = lDoc.CreateTextNode(mBattery.xEfficiencyDischarge.ToString());
                lEntry.AppendChild(lText);

                lEntry = lDoc.CreateElement("Aansluiting");
                lRoot.AppendChild(lEntry);
                lText = lDoc.CreateTextNode(mConnectionLabel);
                lEntry.AppendChild(lText);

                lEntry = lDoc.CreateElement("Contract");
                lRoot.AppendChild(lEntry);
                lText = lDoc.CreateTextNode(mProviderLabel);
                lEntry.AppendChild(lText);
                lDoc.Save(Path.Combine(Parameters.GetInstance.xDataDir, mName, cFileName));
                mChanged = false;
            }
        }
    }
}
