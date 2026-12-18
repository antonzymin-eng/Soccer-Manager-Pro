# Recompute Shot Mechanics #6 §3.2.11 and §3.6.8 worked examples with the formulas as written in the spec
# and as shipped in src/shot-mechanics (VFloor 24 per ERR-006-004, KickPower ceiling scaling).
def v_spec(p, attr, fat, bm, wf, vfloor=10.0, zone=1.0, spin=0.0):
    vb = vfloor + attr/20*(35-vfloor)*p
    return vb*zone*(1-0.25*spin)*(1-0.20*fat)*bm*wf
def v_code(p, attr, fat, bm, wf, kp=20, zone=1.0, spin=0.0):
    ceil = 24 + kp/20*(35-24)
    vb = 24 + attr/20*(ceil-24)*p
    return vb*zone*(1-0.25*spin)*(1-0.20*fat)*bm*wf
rows = [("Elite close max",1.0,18,0.0,1.0,1.0,1.0,0.0,32.5),
        ("Average mid 60%",0.6,10,0.3,0.9,1.0,1.0,0.0,16.2),
        ("Poor fatigued half",0.5,6,1.0,0.85,1.0,1.0,0.0,9.8),
        ("Chip BelowCentre",0.7,14,0.2,0.95,1.0,0.75,1.0,13.9),
        ("Weak foot moderate",0.65,12,0.4,0.9,0.72,1.0,0.0,11.4)]
print("§3.2.11 row | table | spec-formula(VFloor10) | shipped(VFloor24,KP20) | shipped(KP10)")
for n,p,a,f,bm,wf,z,s,t in rows:
    print(f"{n:20s} {t:6.1f} {v_spec(p,a,f,bm,wf,zone=z,spin=s):8.2f} {v_code(p,a,f,bm,wf,20,z,s):8.2f} {v_code(p,a,f,bm,wf,10,z,s):8.2f}")
# §3.6.8 poor-striker example
na=1/20; base=4.0*(1-na)+0.5*na; press=1+0.9*0.8*(1-5/20)
print(f"§3.6.8 poor striker: base={base:.3f} (spec 4.0)  pressure={press:.3f} (spec 1.72)")
bms=0.77; print(f"§3.6.8 elite BodyShape(0.77)={1+(1-bms)**2:.4f} (spec 1.06)")
