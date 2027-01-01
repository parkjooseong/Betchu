// Run node gear.cjs with @resvg/resvg-js 2.6.2 installed. No system fonts or external images.
// Array order matches Betchu.Gear.Items. The 128-unit artboard leaves space for silhouette glints.
const { Resvg } = require('@resvg/resvg-js');
const fs = require('node:fs');
const path = require('node:path');

const palette = {
  gold: ['FFFED0', 'FFE475', 'FFAD34', 'B45024'],
  silver: ['FFFFFF', 'E4F7FF', '97BCD9', '5468AC'],
  wood: ['FFE3A4', 'ECA459', 'B85B3D', '713237'],
  leaf: ['EEFFA5', 'B8EC58', '37BC72', '116664'],
  rose: ['FFF4C1', 'FFAA9B', 'FB486B', 'AC225C'],
  ocean: ['E1FFFF', '5EEBFA', '1C9EEC', '353B9A'],
  ice: ['FFFFFF', 'D7FDFF', '7ADAFE', '647CD3'],
  violet: ['F7E5FF', 'DC97FA', '9453E4', '4E288C'],
  dusk: ['CBAAFF', '7D77D9', '414293', '2F205B'],
  fire: ['FFFCA0', 'FFBA28', 'FF532A', 'BF2342'],
  mint: ['FAFFCC', '70FFCD', '21C0BB', '35539B'],
};

const defs = Object.entries(palette).map(([name, stops]) =>
  `<linearGradient id="${name}" x1=".24" y1="0" x2=".59" y2="1">${stops.map((c, i) =>
    `<stop offset="${[0, .28, .66, 1][i]}" stop-color="#${c}"/>`).join('')}</linearGradient>`
).join('');
const color = c => palette[c] ? 'url(#' + c + ')' : c;
const ink = '#542C57';
const style = (fill, stroke, w) =>
  `fill="${color(fill)}" stroke="${color(stroke)}" stroke-width="${w}"`;
const shape = (d, c, edge=ink, w=3.4) => `<path d="${d}" ${style(c,edge,w)}/>`;
const line = (d, c='#FFFCE4', w=3) => shape(d, 'none', c, w);
const disc = (x, y, r, c, edge=ink, w=3.4) =>
  `<circle cx="${x}" cy="${y}" r="${r}" ${style(c,edge,w)}/>`;
const group = (transform, art) => `<g transform="${transform}">${art}</g>`;
const pair = art => art + group('translate(128 0) scale(-1 1)', art);
const at = (x,y,s,art) => group('translate('+x+' '+y+') scale('+s+')',art);
const glint = (x,y,r,c='gold') => at(x,y,r/10,shape(
  'M0 -13Q2 -2 11 0Q2 2 0 13Q-2 2 -11 0Q-2 -2 0 -13Z',c,'#A86439',1.5));
const star = (x,y,r,c='gold') => at(x,y,r/20,
  shape('M-3 -18Q0 -24 3 -18L8 -8 18 -6Q24 -5 19 0L11 7 13 17Q14 23 8 20L0 15 -8 20Q-14 23 -13 17L-11 7 -19 0Q-24 -5 -18 -6L-8 -8Z',c) +
  line('M-13 -3L-6 -5 -1 -14','#FFFFDD',3));
const gem = (x,y,r,c='ocean') => disc(x,y,r,'gold',ink,2.7) +
  disc(x,y,r*.73,c,'#A75331',1.6) + disc(x-r*.28,y-r*.33,r*.19,'#FFF','none');
const heart = (x,y,s,c='rose') => at(x,y,s,shape(
  'M0 -10C-13 -30 -38 -8 -17 10L0 24 17 10C38 -8 13 -30 0 -10Z',c) +
  line('M-17 -1Q-16 -9 -10 -9','#FFF9D1',4));
const leaf = (x,y,angle,s=1,c='leaf') => group(
  'translate('+x+' '+y+') rotate('+angle+') scale('+s+')',
  shape('M0 0Q-29 -20 -1 -50Q26 -23 0 0Z',c)+line('M-1 -4L-2 -32','#FEFFC5',3));
const tilt = art => group('rotate(42 64 64)',art);
const shaft = c => line('M64 22V124',ink,15)+shape('M59 21H69V124H59Z',c,'none')+
  disc(64,121,8,'gold')+line('M60 106V115','#FFE7A0',2);
const sword = (c,stone,blade='M49 74V22L64 -5 79 22V74Z') => tilt(
  shaft('wood')+shape(blade,c)+
  shape('M64 6L73 24 69 67 64 72Z','#FFFFFF66','none')+
  line('M55 59V27L62 12','#FFF9E9',3)+
  line('M58 93L70 98M58 103L70 108','#FFD568',3)+
  shape('M30 61Q44 71 64 68Q84 71 98 61L93 82 75 85 64 94 53 85 35 82Z','gold')+
  line('M38 70L51 74')+gem(64,78,12,stone));
const shield = (c, symbol) =>
  shape('M64 9L111 26Q116 91 64 118 12 91 17 26Z','gold')+
  shape('M64 21L100 34Q100 85 64 105 28 85 28 34Z',c,ink,2.6)+
  line('M24 50V31L61 16')+line('M34 53L35 40 60 30','#FFFFFF99',5)+symbol;
const armor = (c, gemColor) =>
  pair(shape('M39 25Q11 23 6 58L32 69 49 42Z','gold'))+
  shape('M37 19L53 23Q64 44 75 23L91 19 100 56 90 81 100 99Q64 120 28 99L38 81 28 56Z',c)+
  shape('M29 51L64 65 99 51 96 65 64 84 32 65Z','gold')+
  line('M38 91L64 100 90 91','#FFDB80',6)+
  line('M38 45L42 30 50 36')+gem(64,67,16,gemColor);
const helm = c =>
  shape('M17 85Q9 20 64 20 119 20 111 85L101 108 83 98V75Q64 64 45 75V98L27 108Z',c)+
  shape('M14 61Q64 39 114 61V75Q64 54 14 75Z','gold')+
  line('M30 45Q36 32 51 29')+gem(64,57,13,'rose');
const wing = c => pair(shape('M59 56Q32 60 7 28Q4 55 19 64L8 65Q11 81 29 83L21 91Q49 104 63 79Z',c)+
  line('M15 45Q23 61 41 64M21 70L36 76','#FFFCE4',4));
const ring = c => shape('M24 75a40 40 0 1 0 80 0a40 40 0 1 0 -80 0ZM37 75a27 27 0 1 1 54 0a27 27 0 1 1 -54 0Z',c)+
  line('M32 77Q32 61 45 51')+line('M87 94L91 88','#FFF1B0',4);
const chain = c => line('M18 19Q29 76 64 77 99 76 110 19',ink,12)+
  line('M18 19Q29 76 64 77 99 76 110 19',c,7)+pair(gem(29,49,8,'ice'));
const branch = c => pair(line('M61 83Q21 65 27 20M34 60L12 43M45 71L49 38',ink,15)+
  line('M61 83Q21 65 27 20M34 60L12 43M45 71L49 38',c,9));
const icons = [
  // Weapons
  sword('wood','leaf')+leaf(43,74,-55,.7),
  tilt(shaft('dusk')+shape('M64 1C77 1 87 13 87 30L97 45Q64 62 31 45L41 30C41 13 51 1 64 1Z','gold')+
    disc(64,53,9,'gold')+line('M36 44Q64 52 92 44',ink,4)+line('M48 24Q49 14 58 11')+
    gem(64,33,11,'rose')+line('M57 66H71M57 73H71','#FFDE64',4)),
  sword('fire','fire','M48 74Q25 51 43 29L49 46Q44 18 69 -8 64 19 82 40L86 22Q107 53 80 74Z')+
    glint(50,26,10),
  sword('silver','violet')+star(54,74,17)+glint(85,14,9),
  tilt(shaft('ocean')+shape('M31 14L50 32 42 33Q41 51 58 52V20H52L64 -9 76 20H70V52Q87 51 86 33L78 32 97 14 98 38Q96 65 64 69 32 65 30 38Z','ocean')+
    line('M63 6V42M35 27L35 36')+gem(64,61,12,'ice')),
  tilt(shaft('wood')+shape('M65 14Q28 40 6 10Q-6 49 30 74L60 43 76 43 96 61Q105 31 92 16Z','violet')+
    shape('M8 14Q10 45 37 62L26 75Q-3 59 8 14Z','silver')+
    line('M23 33Q40 43 57 31')+star(64,30,16)),
  tilt(shape('M55 107Q21 78 35 43L49 59Q34 34 67 -7 74 26 87 39L93 22Q112 60 78 77L89 78 60 107Z','fire')+
    line('M64 24Q82 58 46 124',ink,10)+line('M64 24Q82 58 46 124','gold',6)+
    line('M40 59L56 76M71 57L88 42','#FFF18A',4)+gem(62,90,12,'rose'))+glint(28,37,8),
  sword('dusk','violet','M47 74L33 43 46 49 39 22 64 -9 89 22 82 49 95 43 81 74Z')+
    star(54,75,19)+glint(89,35,10)+glint(52,18,8,'violet'),
  // Armor
  shield('leaf', leaf(49,87,30,1.17)),
  shape('M56 36Q47 14 67 6L76 14Q61 20 67 36Z','wood')+helm('wood')+leaf(65,25,75,.84),
  shield('rose', at(32,21,.5,branch('#FFE3B8'))+gem(64,72,13,'ice')),
  pair(shape('M44 54Q20 40 23 12Q48 8 59 48Z','silver')+
    line('M33 23L46 42','#F599B7',7))+
    shape('M64 36Q37 36 31 55L10 99 38 97 64 113 90 97 118 99 97 55Q91 36 64 36Z','violet')+
    line('M41 69L30 90M82 67L95 92','#FFD886',5)+star(64,56,16),
  pair(disc(26,46,18,'silver')+disc(39,31,16,'ice'))+armor('silver','ocean'),
  pair(shape('M29 76L6 37 28 44 20 13 50 36Z','ice'))+armor('ocean','ice')+glint(107,85,10),
  shield('fire',disc(64,57,23,'gold')+pair(line('M35 61H57M44 46L53 54','#FFF5A2',5))+
    shape('M30 63H98L88 80H40Z','fire',ink,2)+line('M37 70H90M52 86H76','#FFE375',5)),
  helm('dusk')+pair(shape('M19 64Q3 49 11 12L36 39 36 51Z','gold')+
    shape('M39 79L10 68 21 89 36 100Z','violet'))+star(64,55,17)+glint(91,18,9),
  // Accessories
  ring('silver')+disc(64,38,25,'mint')+disc(64,38,17,'mint','#126677',2)+
    pair(disc(57,38,4,ink,'none')),
  chain('#FFDC83')+shape('M64 44Q15 102 64 115 113 102 64 44Z','gold')+
    shape('M64 60Q33 99 64 106 95 99 64 60Z','ocean',ink,2)+line('M53 91L58 80'),
  ring('gold')+pair(disc(36,42,12,'gold'))+heart(64,37,1.34),
  pair(shape('M45 62L21 110 41 102 51 117 64 68Z','rose')+
    shape('M64 46Q9 1 11 43L12 76Q18 91 64 67Z','rose')+
    line('M20 47L21 34 31 35')+line('M29 50L54 59','#A93660',4))+
    gem(64,56,18,'leaf'),
  chain('#C2ECFF')+disc(64,78,37,'dusk')+
    shape('M56 48C5 91 74 139 94 80Q50 99 56 48Z','gold')+star(74,64,14)+glint(104,58,8),
  wing('silver')+gem(64,65,22,'ice')+glint(65,31,10),
  shape('M21 88L10 37 39 55 64 17 89 55 118 37 107 88Z','gold')+
    shape('M18 84Q64 72 110 84L106 104Q64 96 22 104Z','gold')+
    pair(disc(12,34,8,'gold')+gem(34,91,7,'ocean'))+
    disc(64,17,8,'gold')+heart(64,62,.85)+line('M40 85L75 82'),
  shape('M31 26H97Q97 49 75 64 97 79 97 102H31Q31 79 53 64 31 49 31 26Z','violet')+
    pair(line('M23 20V110',ink,11)+line('M23 20V110','#FFCF5F',6))+
    shape('M44 36H84L64 65 86 96H42L64 65Z','gold','#FFF3AC',2)+
    shape('M15 11H113V29H15ZM15 99H113V117H15Z','gold')+star(64,63,14)+glint(103,52,12),
  // Mastery
  disc(64,24,17,'gold')+disc(64,24,9,'dusk')+
    shape('M28 66L25 27 52 42Q64 38 76 42L103 27 100 66C130 126 -2 126 28 66Z','violet')+
    pair(shape('M32 39L35 54 44 47Z','gold',ink,2)+line('M15 75H30M15 88L31 84','#FFE17F',4))+
    star(64,73,25)+glint(103,18,9),
  branch('#6BE6FF')+pair(gem(27,22,9,'mint')+gem(49,38,7,'ice'))+
    shape('M64 45Q10 98 64 115 118 98 64 45Z','gold')+
    shape('M64 60Q28 98 64 105 100 98 64 60Z','ocean',ink,2)+line('M52 89L58 77'),
  pair(shape('M64 75Q42 32 12 21L20 52 7 55 25 77 11 82Q35 103 64 95Z','fire')+
    line('M24 40Q38 71 58 81M22 62L48 84','#FFEF8D',4))+
    gem(64,83,22,'rose')+glint(64,31,11),
  branch('#FFCA71')+pair(leaf(35,63,-59,.75)+leaf(43,48,12,.67,'mint'))+
    shape('M64 41L94 63 84 101 64 117 44 101 34 63Z','gold')+
    shape('M64 54L83 67 76 92 64 104 52 92 45 67Z','leaf',ink,2)+glint(62,71,10),
];

const target = path.join(__dirname,'../Assets/Resources/Art');
fs.mkdirSync(target, {recursive:true});
if (icons.length !== 28) throw new Error('Invalid gear count');
icons.forEach((art, id) => {
  const shine = glint(109, 30, 8) + glint(20, 97, 5);
  const svg = `<svg xmlns="http://www.w3.org/2000/svg" width="144" height="144" viewBox="0 0 128 128">
    <defs>${defs}</defs>
    <g transform="translate(64 64) scale(${id === 5 ? .83 : .94}) translate(-64 ${id === 5 ? -57 : -64})" stroke-linecap="round" stroke-linejoin="round">
      ${id%8 >= 4 && id < 24 ? shine : ''}${art}
    </g>
  </svg>`;
  const png = new Resvg(svg, {font: {loadSystemFonts: false}}).render().asPng();
  fs.writeFileSync(path.join(target, 'gear'+id+'.png'), png);
});
