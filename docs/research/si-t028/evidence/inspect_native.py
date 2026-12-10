
from pathlib import Path
import sys,re
sys.path.insert(0, sys.argv[1])
from inspect_native_build import Image,disassembler
img=Image(Path(sys.argv[2]),27205166)
decode=disassembler(Path(sys.argv[3]))
methods=img.methods('Runtime.dll')
lookup={}
for name,token,va in methods:
 if va:lookup.setdefault(va,[]).append(name)
def dump(rva,span,full=False):
 print(f'\nRVA {rva:08X}', '/'.join(lookup.get(img.base+rva,[])))
 for a,_,op,arg in decode(img,img.base+rva,span):
  if op=='int3':break
  if not full and not (op in ('call','jmp') or arg.startswith(('dword ptr [','byte ptr [','qword ptr ['))):continue
  target=lookup.get(int(arg,16),[]) if re.fullmatch('0x[0-9a-f]+',arg) else []
  print(f'{a-img.base:08X} {op} {arg}' + (' ; '+ '/'.join(target[:3]) if target else ''))
for a,n,f in [(0x2867878,0x130,True),(0x2626510,423,False),(0x26f75a0,455,False),(0x26f8c90,57,True),(0x2708940,561,False),(0x2708820,275,True),(0x28bcdc0,646,False),(0x28a9b40,592,False),(0x28bec30,201,False),(0x26911c0,510,False)]:
 dump(a,n,f)

from inspect_native_build import scalar
for rva,n in [(0x2852410,127),(0x2851A30,180),(0x28BEC30,201),(0x28C0160,1444),(0x3662E70,212),(0x26CA800,150)]:
 dump(rva,n,True)
u=scalar(img.binary,img.offset(img.base+0x4E69030),'Q')
types=scalar(img.binary,img.offset(img.base+0x4799170+56),'Q')
ty=scalar(img.binary,img.offset(types+8*((u&0x1fffffff)>>1)),'Q')
td=scalar(img.binary,img.offset(ty),'Q')
assert td==2106
print("Offer modifier definition",td,img.text(scalar(img.meta,scalar(img.meta,160)+88*td)))
limit=scalar(img.binary,img.offset(img.base+0x3CB8BC0),'f')
assert limit==-1.0
print("Offer limit sentinel",limit)

armor_constants = {label:scalar(img.binary,img.offset(img.base+next_rva+disp),"f")
    for label,next_rva,disp in (("denominator",0x26CA85B,0x17448A5),
                                ("numerator",0x26CA863,0x1744899),
                                ("intercept",0x26CA86B,0x15EE32D))}
assert abs(armor_constants["numerator"]-0.007)<1e-8
assert abs(armor_constants["denominator"]-0.016)<1e-8
assert armor_constants["intercept"]==1.0
print("Pinned Armor Float32 constants", armor_constants)
