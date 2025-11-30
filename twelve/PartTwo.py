from jsonData import json




def AddFromDict(dictObj):
    valueParent=0
    valueChild=0
    foundRed=False
    for key in dictObj:
        if(type(dictObj[key])==dict):
            returned=AddFromDict(dictObj[key])
            valueChild+=returned

        elif(type(dictObj[key])==list):
            returned=AddFromList(dictObj[key])
            valueChild+=returned

        elif(type(dictObj[key])==int):
            valueParent+=dictObj[key]

        elif(type(dictObj[key])==str):
            if(dictObj[key]=="red"):
                foundRed=True
        else:
            print("Unknown type:", type(dictObj[key]))
    if(not foundRed):
        return valueParent + valueChild
    else:
        return 0


def AddFromList(listObj:list):
    value=0
    for item in listObj:
        if(type(item)==dict):
            returned=AddFromDict(item)
            value+=returned
                
        elif(type(item)==list):
            returned=AddFromList(item)
            value+=returned

        elif(type(item)==int):
            value+=item

        elif(type(item)==str):
            pass
        else:
            print("Unknown type:", type(item))
    return value


print(AddFromDict(json))