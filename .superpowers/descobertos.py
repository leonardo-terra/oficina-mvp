import sys, xml.etree.ElementTree as ET, collections
faltam = collections.defaultdict(set); cobertas = collections.defaultdict(set)
for pacote in ET.parse(sys.argv[1]).getroot().iter('package'):
    if pacote.get('name') != 'Oficina.Application': continue
    for c in pacote.iter('class'):
        for l in c.iter('line'):
            (cobertas if int(l.get('hits')) else faltam)[c.get('filename')].add(int(l.get('number')))
for f in sorted(faltam):
    n = sorted(faltam[f] - cobertas[f])
    if n: print(f.split('Oficina.Application')[-1], len(n), n)
