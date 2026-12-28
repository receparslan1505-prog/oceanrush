"""Ocean Rush • Maya. Original 1024² UV artwork. Run with Python, NumPy and Pillow."""
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw

root = Path(__file__).resolve().parents[1]
atlas = Image.new('RGB', (1024, 1024), '#b76041')
rng = np.random.default_rng(13)


def rgb(hexcode):
    return np.array(bytes_to_rgb(hexcode), float)


def bytes_to_rgb(h):
    return tuple(bytes.fromhex(h))


def tile(x, y, w, h, base):
    global u, v, c, at
    at = x, y
    v, u = np.mgrid[:h, :w]
    v, u = (v-8)/(h-16), (u-8)/(w-16)
    c = np.zeros((h, w, 3)) + rgb(base)


def tint(mask, color):
    c[:] += (rgb(color)-c)*np.clip(mask, 0, 1)[..., None]


def shade(f):
    c[:] *= (1+f)[..., None]


def bell(d, r):
    return np.exp(-(d/r)**2)


def finish(noise=1.4):
    shade(rng.normal(0, noise/200, u.shape))
    atlas.paste(Image.fromarray(np.clip(c, 0, 255).astype('uint8')), at)


# Head uses a wider UV span between the ears. Features follow the cheek and nose loops.
tile(0, 0, 512, 384, 'cd7752')
a = abs(u-.5)*3.75
h = .15-.295*v
shade(.13*bell(a, .93)-.18*bell(h+.15, .032)-.12*bell(h-.073, .031))
tint(.58*bell(a-.56, .29)*bell(h+.047, .025), 'e05e4c')
tint(.39*bell(a-.418, .27)*bell(h-.004, .025), '713139')
tint(.69*bell(a, .14)*bell(h+.046, .009), 'a54339')
tint(.56*bell(a, .07)*bell(h+.031, .008), 'ffc08c')
tint(.65*bell(a-.092, .042)*bell(h+.044, .003), '732a2a')
tint(.52*bell(a, .26)*bell(h+.096, .006), 'ac4b39')
tint(.8*bell(a-.45, .18)*bell(h+.031, .006), 'ffbd86')
# Smile and lip highlights
r = a/.352
lip = -.078+.011*r**2+.0016*np.sin((u-.5)*17)
tint((r<1)*(h>lip-.012*(1-r*r))*(h<lip+(.006+.003*bell(r-.3, .2))*(1-r*r)), 'bf4036')
tint((r<1.04)*(abs(h-lip)<.0055*(1.22-r*r)), '6c242a')
tint((r<.84)*(h>lip-.0023*(1-(r/.84)**2))*(h<lip+.0041*(1-(r/.84)**2)), 'fff2d9')
tint(.88*bell(h-lip+.009, .0015)*bell(a, .13), 'ffa080')
# Almond-shaped eyes, upper eyelid, iris and reflections
x = (a-.437)/.266
y = (h+.009-.004*x)/.016
top = 1.04-1.03*x*x
bottom = -.81+.82*x*x
eye = (abs(x)<1)&(y<top)&(y>bottom)
tint((abs(x)<1.03)&(y>bottom-.115)&(y<top), '7e372e')
tint(eye, 'fff2db')
iris = np.hypot((x+.054)*1.74, y-.03)
tint(eye & (iris<1.05), '361821')
tint(eye & (iris<.88), '945128')
tint(eye & (iris<.72)&(y<-.22), 'de893d')
tint(eye & (iris<.63), '170f21')
tint(.33*eye*bell(y-top, .44), '452035')
glint = np.where(u>.5, -.24, .126)
tint(eye & (np.hypot((x-glint)*1.74, y-.28)<.235), 'fffdeb')
tint(eye & (np.hypot((x+.02)*1.74, y+.43)<.105), 'ffda95')
lash = np.maximum(top, (x-1)*1.26)
tint((x>-.98)&(x<1.32)&(y>lash-.08)&(y<lash+.37*np.minimum(1, (x+1)*1.2)*np.minimum(1,(1.32-x)*2.8)), '27111f')
tint(.42*(abs(x)<1)*bell(y-top-.62, .081), '883733')
brow = .029+.007*bell(x-.31, .66)-.006*x*x+.003*np.sin(20*(u-.5))
tint((x>-1.03)&(x<1.21)&(abs(h-brow)<.0061*np.minimum(1,(x+1.03)*5)*np.minimum(1,(1.21-x)*.94)), '321725')
for side in (-1,1):
    for _ in range(12):
        d = rng.uniform(.18,.78)
        tint(.53*bell((u-.5)*3.75-side*d, rng.uniform(.009,.021))*bell(h+rng.uniform(.034,.055), .0017), '84352b')
finish()

# Long, tapered bands on the crown and knot
tile(512, 0, 512, 224, '36202e')
p = 2*np.pi*(u+.021*np.sin(6*v+6.28*u)+.025*v)
shade(.15*np.sin(17*p)+.08*np.cos(52*p)+.06*np.sin(113*p)-.27*bell(v, .24))
tint((.28+.19*np.cos(24*p)+.09*np.sin(77*p))*bell(v-.54-.08*np.sin(7*p), .144), '985343')
tint(.28*bell(v-.71, .08), '603447')
finish()

# Rash guard, collar, shaped side panels, sunset bands and fitted waistband
tile(0, 384, 512, 384, 'ff7227')
a = abs(u-.5)
h = .49-.58*v
panel = a+.026*np.cos(10*h)-.017*np.sin(21*h)
tint((panel>.17)&(panel<.33), 'e54627')
tint((panel>.204)&(panel<.296), 'af3029')
tint(abs(panel-.171)<.0032, 'ffd897')
tint(abs(panel-.329)<.0032, 'ffb758')
stripe = h-.286-.039*np.cos(6.28*(u-.5)+.62)
tint(abs(stripe)<.024, 'ffe396')
tint(abs(stripe+.037)<.005, 'fff5ce')
tint((stripe>.021)&(stripe<.031), 'ffad25')
# Long back zip
tint((a>.492)&(h>.106), '742d32')
tint((a>.496)&(h>.106), 'ffb247')
tint(h>.456, '22273b')
tint((h>.459)&(h<.464), 'ffb03a')
tint(h<.099, '19253c')
tint((h<.094)&(h>.087), 'ffbe57')
tint((h<.079)&(h>.064), '344360')
tint((h<.058)&(h>.054), '101426')
fold = h+.019*np.sin(19*u)
shade(.09*np.sin(146*fold)*bell(h-.128,.066)+.03*np.sin(293*fold)*bell(h-.156,.086)
      -.17*bell(h-.249,.035)-.22*bell(h-.435,.043)-.11*bell(h-.069,.032)
      +.014*np.cos(1320*u+384*v))
finish(2.6)

# Upper arm through fingertips. Centre of this island faces forward.
tile(512,224,256,576,'cc7450')
d = .15+.74*v
a = abs(u-.5)
tint(d<.337, 'fd7128')
tint((d<.337)&(a>.29), 'd83c26')
tint((d>.276)&(d<.307), 'ffe492')
tint((d>.312)&(d<.318), 'ffad32')
tint((d>.324)&(d<.34), '24304b')
shade(-.25*bell(d-.34,.017)-.11*bell(d-.424,.027)-.16*bell(d-.689,.014)+.11*bell(a,.22)
      -.06*bell(d-.773,.008)-.06*bell(d-.814,.004)+.018*np.sin(755*u)*(d<.337))
tint(.26*bell(d-.856,.057),'ff9874')
finish()

# Board shorts, bare shins and ankles
tile(768,224,256,768,'cf7955')
h = -.86*v
a = abs(u-.5)
hem = -.216+.026*np.exp(-((u-.75)/.082)**2)
tint(h>hem,'1b2944')
tint((h>hem)&(abs(u-.75)<.078),'334462')
tint((h>hem)&(abs(u-.67)<.005),'ff9e37')
tint((h>hem)&(h<hem+.015),'ffc257')
tint((h>hem+.02)&(h<hem+.024),'fff2be')
shade(.12*bell(a,.18)-.19*bell(h-hem,.018)+.058*np.sin(134*h+19*u)*bell(h+.11,.061)
      -.14*bell(h+.395,.024)+.07*bell(h+.36,.031)-.15*bell(h+.765,.021))
tint(np.clip(1+h/.09,0,1),'19253c')
tint(.27*bell(h+.376,.053),'bd553b')
finish()
tile(0,768,256,256,'cb724e')
shade(.15*bell(v-.62,.3)-.23*bell(v,.18)-.1*bell(u-.5,.22))
finish()
tile(256,768,256,256,'c66d49')
shade(-.35*bell(v-.18,.3)+.14*bell(u-.5,.26))
finish()

# Small island swatches for jewellery, straps, seams and the surf watch
draw = ImageDraw.Draw(atlas)
for i,col in enumerate(('ffcc52','fff1c2','192039','54ecdc','e94d22','ffa873','4d2532','a64c39')):
    x,y = 512+i%4*64,800+i//4*72
    draw.rectangle((x,y,x+63,y+71),fill='#'+col)
# Sun crest on the left front of the jersey
draw.ellipse((293,454,319,479),fill='#fff1b5')
draw.polygon([(290,469),(302,462),(314,466),(322,463),(322,468),(312,471),(302,468),(290,473)],fill='#f15a27')
atlas.save(root/'Assets/_OceanRush/Runtime/Resources/MayaSunset.png')
