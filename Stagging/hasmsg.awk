BEGIN                           {FS = " "}
/aspect/                        {inas = 1
                                 entity = $2
                                 sub("\n", "", entity)
                                 sub("\r", "", entity)
                                 inas = 1
                                 hasmsg = 0
                                }   
/@XmlElement MsgId/ && inas     {hasmsg = 1
                                 txt = $4
                                 sub("\r", "", txt)
                                 sub("\n", "", txt)
                                 }
/}/ && inas && hasmsg           {
                                 print FILENAME "\tYES\t" entity "\t" txt
                                 inas = 0
                                 txt = ""
                                }
/}/ && inas &&!hasmsg           {print FILENAME "\tNO\t" entity
                                 inas = 0
                                }
