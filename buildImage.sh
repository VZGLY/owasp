rm ./ctfImage/bstorm-ctf.tar.gz
rm ctfImage.tar.gz
rm ctfImage_v2.tar.gz
docker build -t bstorm-ctf .
docker save bstorm-ctf > ./ctfImage/bstorm-ctf.tar.gz

tar -czvf ctfImage.tar.gz ctfImage