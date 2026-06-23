/^\(/            		{inkey = 1}
/^\)/					{inkey = 0}

/^}/ && !invalue		{gsub("}", "{")}

/^{/            		{invalue = 1}
/^}/					{invalue = 0}

/^\)/ && invalue		{gsub(")", "}")}

/^\[/            		{inextent = 1}
/^\]/					{inextent = 0}
						{print}
						