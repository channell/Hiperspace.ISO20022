BEGIN           {last = ""}

/XmlAttribute/  {sub("XmlElement", "XmlText", last)}
NR > 1          {print last}
                {last = $0}
END             {print last}

