#!/bin/sh

python3 main.py \
  ./igdbapi.proto IGDB.Models.IgdbEntities \
  ./output \
  --skip=Count,MultiQueryResultArray,TestDummy,TestDummyEnumTestEnum,Search \
  --image=Artwork,CharacterMugShot,CompanyLogo,Cover,EventLogo,GameEngineLogo,PlatformLogo,Screenshot