/aspect/    {print 
             inas = 1
            }
inas        {gsub(/\{/, "(");
            }
 /}/        {inas = 0}
inas        {gsub(/\}/, ")");
             print
            }
