# Verificação local: executa o roteiro .http e mostra o status e um resumo de cada resposta.
import json, re, sys, urllib.error, urllib.request

arquivo, env = sys.argv[1], sys.argv[2]
segredos = dict(l.strip().split("=", 1) for l in open(env, encoding="utf-8") if "=" in l and not l.startswith("#"))
texto = open(arquivo, encoding="utf-8").read()
respostas, variaveis = {}, dict(re.findall(r"^@(\w+)\s*=\s*(\S+)", texto, re.M))


def resolver(m):
    chave = m.group(1)
    if chave.startswith("$dotenv "):
        return segredos[chave.split()[1]]
    if ".response.body." in chave:
        nome, campo = chave.split(".response.body.")
        return str(respostas[nome][campo])
    return variaveis[chave]


for bloco in re.split(r"^###", texto, flags=re.M)[1:]:
    linhas = bloco.split("\n")
    titulo, resto = linhas[0].strip(), linhas[1:]
    nome = next((l.split()[-1] for l in resto if l.startswith("# @name")), None)
    resto = [l for l in resto if not l.startswith("#")]
    corpo_bloco = re.sub(r"\{\{(.+?)\}\}", resolver, "\n".join(resto).strip())
    cabecalho, _, corpo = corpo_bloco.partition("\n\n")
    inicio, *headers = cabecalho.split("\n")
    metodo, url = inicio.split(" ", 1)
    pedido = urllib.request.Request(url, method=metodo, data=corpo.encode() if corpo else None)
    for h in headers:
        k, v = h.split(": ", 1)
        pedido.add_header(k, v)
    try:
        with urllib.request.urlopen(pedido, timeout=20) as r:
            status, dados = r.status, r.read().decode()
    except urllib.error.HTTPError as e:
        status, dados = e.code, e.read().decode()
    try:
        obj = json.loads(dados)
    except ValueError:
        obj = {}
    if nome:
        respostas[nome] = obj
    resumo = {k: obj[k] for k in ("status", "total", "saldo", "quantidadeOs", "mediaMinutos") if k in obj}
    print(f"{status} {titulo} {json.dumps(resumo, ensure_ascii=False) if resumo else ''}")
