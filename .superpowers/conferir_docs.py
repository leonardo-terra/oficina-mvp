import re, pathlib
codigo = "\n".join(p.read_text(encoding='utf-8-sig') for base in ('src','tests') for p in pathlib.Path(base).rglob('*.cs') if not {'bin','obj'} & set(p.parts))
doc = pathlib.Path('docs/ddd/rastreabilidade.md').read_text(encoding='utf-8')
faltando = set()
for trecho in re.findall(r'`([^`]+)`', doc):
    if trecho.startswith(('src/','tests/')):
        if not pathlib.Path(trecho).exists(): faltando.add(trecho)
    elif not trecho.startswith(('POST','GET','DELETE','...','/')) and trecho not in ('CHECK',):
        for nome in trecho.split('.'):
            if not re.search(r'\b%s\b' % re.escape(nome), codigo): faltando.add(trecho)
print('citados no documento e ausentes no código:', sorted(faltando) or 'nenhum')
eventos = re.findall(r'record (\w+)\([^)]*\)\s*:\s*IEventoDominio', codigo)
for arquivo in ('docs/ddd/event-storming.md','docs/ddd/rastreabilidade.md'):
    t = pathlib.Path(arquivo).read_text(encoding='utf-8')
    print(arquivo, 'eventos do código não documentados:', [e for e in eventos if e not in t] or 'nenhum', f'(total {len(eventos)})')
links = []
for md in ['README.md', *pathlib.Path('docs').rglob('*.md')]:
    md = pathlib.Path(md)
    if 'evidencias' in md.parts or md.name == 'cobertura.md': continue
    for alvo in re.findall(r'\]\((?!http|#)([^)]+)\)', md.read_text(encoding='utf-8')):
        if not (md.parent / alvo).exists(): links.append(f'{md}: {alvo}')
print('links relativos quebrados:', links or 'nenhum')
