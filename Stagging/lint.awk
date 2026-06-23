BEGIN					{ inkey = 0; invalue = 0; inextent = 0}
/^entity/				{curitem = $2}
/^value/				{curitem = $2}
/^segment/				{curitem = $2}

/^\)/ && !inkey			{print FILENAME "," curitem ",\n\t" FNR ", unexpected (" }
/^\(/ && inkey			{print FILENAME "," curitem ",\n\t" FNR ", unexpected )" }

/^\(/            		{inkey = 1}
/^\)/					{inkey = 0}

/^{/ && inkey			{print FILENAME "," curitem ",\n\t" FNR ", unexpected {" }

/^{/            		{invalue = 1}
/^}/					{invalue = 0}

/^\[/ && inkey			{print FILENAME "," curitem ",\n\t" "unexpected [," $0 }

/^\[/            		{inextent = 1}
/^\]/					{inextent = 0}
						