for file in *.hilang; do
	awk -f attrib.awk $file > edt/$file
done

