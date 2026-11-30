# ZAP Scanning Report

ZAP by [Checkmarx](https://checkmarx.com/).


## Summary of Alerts

| Risk Level | Number of Alerts |
| --- | --- |
| High | 0 |
| Medium | 0 |
| Low | 1 |
| Informational | 2 |




## Insights

| Level | Reason | Site | Description | Statistic |
| --- | --- | --- | --- | --- |
| Medium | Exceeded High | http://api:8080 | Percentage of responses with status code 4xx | 96 % |
| Low | Warning |  | ZAP warnings logged - see the zap.log file for details | 9    |
| Info | Informational | http://api:8080 | Percentage of responses with status code 2xx | 3 % |
| Info | Informational | http://api:8080 | Percentage of endpoints with content type application/json | 10 % |
| Info | Informational | http://api:8080 | Percentage of endpoints with content type application/problem+json | 9 % |
| Info | Informational | http://api:8080 | Percentage of endpoints with content type text/html | 1 % |
| Info | Informational | http://api:8080 | Percentage of endpoints with method DELETE | 9 % |
| Info | Informational | http://api:8080 | Percentage of endpoints with method GET | 48 % |
| Info | Informational | http://api:8080 | Percentage of endpoints with method POST | 35 % |
| Info | Informational | http://api:8080 | Percentage of endpoints with method PUT | 6 % |
| Info | Informational | http://api:8080 | Count of total endpoints | 122    |
| Info | Informational | http://api:8080 | Percentage of slow responses | 1 % |







## Alerts

| Name | Risk Level | Number of Instances |
| --- | --- | --- |
| Unexpected Content-Type was returned | Low | 2 |
| A Client Error response code was returned by the server | Informational | 126 |
| Non-Storable Content | Informational | Systemic |




## Alert Detail



### [ Unexpected Content-Type was returned ](https://www.zaproxy.org/docs/alerts/100001/)



##### Low (High)

### Description

A Content-Type of text/html was returned by the server.
This is not one of the types expected to be returned by an API.
Raised by the 'Alert on Unexpected Content Types' script

* URL: http://api:8080/swagger/
  * Node Name: `http://api:8080/swagger/`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `text/html`
  * Other Info: ``
* URL: http://api:8080/swagger/index.html
  * Node Name: `http://api:8080/swagger/index.html`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `text/html`
  * Other Info: ``


Instances: 2

### Solution



### Reference




#### Source ID: 4

### [ A Client Error response code was returned by the server ](https://www.zaproxy.org/docs/alerts/100000/)



##### Informational (High)

### Description

A response code of 404 was returned by the server.
This may indicate that the application is failing to handle unexpected input correctly.
Raised by the 'Alert on HTTP Response Code Error' script

* URL: http://api:8080/api/clientes/id
  * Node Name: `http://api:8080/api/clientes/id`
  * Method: `DELETE`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/clientes/id/
  * Node Name: `http://api:8080/api/clientes/id/`
  * Method: `DELETE`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/itens-estoque/id
  * Node Name: `http://api:8080/api/itens-estoque/id`
  * Method: `DELETE`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/itens-estoque/id/
  * Node Name: `http://api:8080/api/itens-estoque/id/`
  * Method: `DELETE`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/pecas/itemId
  * Node Name: `http://api:8080/api/ordens-servico/id/pecas/itemId`
  * Method: `DELETE`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/pecas/itemId/
  * Node Name: `http://api:8080/api/ordens-servico/id/pecas/itemId/`
  * Method: `DELETE`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/servicos/servicoId
  * Node Name: `http://api:8080/api/ordens-servico/id/servicos/servicoId`
  * Method: `DELETE`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/servicos/servicoId/
  * Node Name: `http://api:8080/api/ordens-servico/id/servicos/servicoId/`
  * Method: `DELETE`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/servicos/id
  * Node Name: `http://api:8080/api/servicos/id`
  * Method: `DELETE`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/servicos/id/
  * Node Name: `http://api:8080/api/servicos/id/`
  * Method: `DELETE`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/veiculos/id
  * Node Name: `http://api:8080/api/veiculos/id`
  * Method: `DELETE`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/veiculos/id/
  * Node Name: `http://api:8080/api/veiculos/id/`
  * Method: `DELETE`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080
  * Node Name: `http://api:8080`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/
  * Node Name: `http://api:8080/`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/1815606229514642750
  * Node Name: `http://api:8080/1815606229514642750`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api
  * Node Name: `http://api:8080/api`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/
  * Node Name: `http://api:8080/api/`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/6024416261048853604
  * Node Name: `http://api:8080/api/6024416261048853604`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/acompanhamento
  * Node Name: `http://api:8080/api/acompanhamento`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/acompanhamento/
  * Node Name: `http://api:8080/api/acompanhamento/`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/acompanhamento/2497895463202122505
  * Node Name: `http://api:8080/api/acompanhamento/2497895463202122505`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/acompanhamento/codigo
  * Node Name: `http://api:8080/api/acompanhamento/codigo`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/acompanhamento/codigo/
  * Node Name: `http://api:8080/api/acompanhamento/codigo/`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `429`
  * Other Info: ``
* URL: http://api:8080/api/acompanhamento/codigo/7177211729176829571
  * Node Name: `http://api:8080/api/acompanhamento/codigo/7177211729176829571`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/acompanhamento/codigo/orcamento
  * Node Name: `http://api:8080/api/acompanhamento/codigo/orcamento`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/acompanhamento/codigo/orcamento/
  * Node Name: `http://api:8080/api/acompanhamento/codigo/orcamento/`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/acompanhamento/codigo/orcamento/2158150651758465006
  * Node Name: `http://api:8080/api/acompanhamento/codigo/orcamento/2158150651758465006`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/acompanhamento/codigo/orcamento/actuator/health
  * Node Name: `http://api:8080/api/acompanhamento/codigo/orcamento/actuator/health`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/auth
  * Node Name: `http://api:8080/api/auth`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/auth/
  * Node Name: `http://api:8080/api/auth/`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/auth/5409949244585348359
  * Node Name: `http://api:8080/api/auth/5409949244585348359`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/clientes%3Fpagina=http%253A%252F%252Fwww.google.com%252F&tamanho=20
  * Node Name: `http://api:8080/api/clientes (pagina,tamanho)`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `400`
  * Other Info: ``
* URL: http://api:8080/api/clientes/8454986659373305850
  * Node Name: `http://api:8080/api/clientes/8454986659373305850`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/clientes/id
  * Node Name: `http://api:8080/api/clientes/id`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/clientes/id/
  * Node Name: `http://api:8080/api/clientes/id/`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/itens-estoque%3Fpagina=http%253A%252F%252Fwww.google.com%252F&tamanho=20
  * Node Name: `http://api:8080/api/itens-estoque (pagina,tamanho)`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `400`
  * Other Info: ``
* URL: http://api:8080/api/itens-estoque/2925059964036427109
  * Node Name: `http://api:8080/api/itens-estoque/2925059964036427109`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/itens-estoque/id
  * Node Name: `http://api:8080/api/itens-estoque/id`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/itens-estoque/id/
  * Node Name: `http://api:8080/api/itens-estoque/id/`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/itens-estoque/id/2199210260290226548
  * Node Name: `http://api:8080/api/itens-estoque/id/2199210260290226548`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/itens-estoque/id/movimentacoes%3Fpagina=1&tamanho=20
  * Node Name: `http://api:8080/api/itens-estoque/id/movimentacoes (pagina,tamanho)`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/itens-estoque/id/movimentacoes/
  * Node Name: `http://api:8080/api/itens-estoque/id/movimentacoes/`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/metricas
  * Node Name: `http://api:8080/api/metricas`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/metricas/
  * Node Name: `http://api:8080/api/metricas/`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/metricas/1354756172025580703
  * Node Name: `http://api:8080/api/metricas/1354756172025580703`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/metricas/tempo-medio-execucao%3FservicoId=servicoId&de=de&ate=ate
  * Node Name: `http://api:8080/api/metricas/tempo-medio-execucao (ate,de,servicoId)`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `400`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico%3Fstatus=status&pagina=1&tamanho=20
  * Node Name: `http://api:8080/api/ordens-servico (pagina,status,tamanho)`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `400`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/7233892354501649165
  * Node Name: `http://api:8080/api/ordens-servico/7233892354501649165`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id
  * Node Name: `http://api:8080/api/ordens-servico/id`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/
  * Node Name: `http://api:8080/api/ordens-servico/id/`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/1256180620862447848
  * Node Name: `http://api:8080/api/ordens-servico/id/1256180620862447848`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/pecas
  * Node Name: `http://api:8080/api/ordens-servico/id/pecas`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `405`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/pecas/
  * Node Name: `http://api:8080/api/ordens-servico/id/pecas/`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `405`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/pecas/9170967517161549653
  * Node Name: `http://api:8080/api/ordens-servico/id/pecas/9170967517161549653`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `405`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/servicos
  * Node Name: `http://api:8080/api/ordens-servico/id/servicos`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `405`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/servicos/
  * Node Name: `http://api:8080/api/ordens-servico/id/servicos/`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `405`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/servicos/4137852706742247305
  * Node Name: `http://api:8080/api/ordens-servico/id/servicos/4137852706742247305`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `405`
  * Other Info: ``
* URL: http://api:8080/api/servicos%3Fpagina=http%253A%252F%252Fwww.google.com%252F&tamanho=20
  * Node Name: `http://api:8080/api/servicos (pagina,tamanho)`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `400`
  * Other Info: ``
* URL: http://api:8080/api/servicos/1941255201382687790
  * Node Name: `http://api:8080/api/servicos/1941255201382687790`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/servicos/id
  * Node Name: `http://api:8080/api/servicos/id`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/servicos/id/
  * Node Name: `http://api:8080/api/servicos/id/`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/veiculos%3FclienteId=clienteId&pagina=1&tamanho=20
  * Node Name: `http://api:8080/api/veiculos (clienteId,pagina,tamanho)`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `400`
  * Other Info: ``
* URL: http://api:8080/api/veiculos/5080481621393882452
  * Node Name: `http://api:8080/api/veiculos/5080481621393882452`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/veiculos/id
  * Node Name: `http://api:8080/api/veiculos/id`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/veiculos/id/
  * Node Name: `http://api:8080/api/veiculos/id/`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/swagger/3030652570661457896
  * Node Name: `http://api:8080/swagger/3030652570661457896`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/swagger/v1
  * Node Name: `http://api:8080/swagger/v1`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/swagger/v1/
  * Node Name: `http://api:8080/swagger/v1/`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/swagger/v1/4611244310618878354
  * Node Name: `http://api:8080/swagger/v1/4611244310618878354`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/acompanhamento/codigo/orcamento/aprovacao
  * Node Name: `http://api:8080/api/acompanhamento/codigo/orcamento/aprovacao ()({documento})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `400`
  * Other Info: ``
* URL: http://api:8080/api/acompanhamento/codigo/orcamento/aprovacao
  * Node Name: `http://api:8080/api/acompanhamento/codigo/orcamento/aprovacao ()({documento})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `429`
  * Other Info: ``
* URL: http://api:8080/api/acompanhamento/codigo/orcamento/aprovacao/
  * Node Name: `http://api:8080/api/acompanhamento/codigo/orcamento/aprovacao/ ()({documento})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `429`
  * Other Info: ``
* URL: http://api:8080/api/acompanhamento/codigo/orcamento/rejeicao
  * Node Name: `http://api:8080/api/acompanhamento/codigo/orcamento/rejeicao ()({documento,motivo})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `400`
  * Other Info: ``
* URL: http://api:8080/api/acompanhamento/codigo/orcamento/rejeicao
  * Node Name: `http://api:8080/api/acompanhamento/codigo/orcamento/rejeicao ()({documento,motivo})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `429`
  * Other Info: ``
* URL: http://api:8080/api/acompanhamento/codigo/orcamento/rejeicao/
  * Node Name: `http://api:8080/api/acompanhamento/codigo/orcamento/rejeicao/ ()({documento,motivo})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `429`
  * Other Info: ``
* URL: http://api:8080/api/auth/login
  * Node Name: `http://api:8080/api/auth/login ()({email,senha})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `401`
  * Other Info: ``
* URL: http://api:8080/api/auth/login
  * Node Name: `http://api:8080/api/auth/login ()({email,senha})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `429`
  * Other Info: ``
* URL: http://api:8080/api/auth/login/
  * Node Name: `http://api:8080/api/auth/login/ ()({email,senha})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `429`
  * Other Info: ``
* URL: http://api:8080/api/clientes
  * Node Name: `http://api:8080/api/clientes ()({nome,documento,email,telefone})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `400`
  * Other Info: ``
* URL: http://api:8080/api/clientes
  * Node Name: `http://api:8080/api/clientes ()({nome,documento,email,telefone})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `409`
  * Other Info: ``
* URL: http://api:8080/api/clientes/
  * Node Name: `http://api:8080/api/clientes/ ()({nome,documento,email,telefone})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `409`
  * Other Info: ``
* URL: http://api:8080/api/clientes/consulta
  * Node Name: `http://api:8080/api/clientes/consulta ()({documento})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `400`
  * Other Info: ``
* URL: http://api:8080/api/clientes/consulta/
  * Node Name: `http://api:8080/api/clientes/consulta/ ()({documento})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `400`
  * Other Info: ``
* URL: http://api:8080/api/itens-estoque
  * Node Name: `http://api:8080/api/itens-estoque ()({codigo,nome,tipo,preco,saldoInicial})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `400`
  * Other Info: ``
* URL: http://api:8080/api/itens-estoque
  * Node Name: `http://api:8080/api/itens-estoque ()({codigo,nome,tipo,preco,saldoInicial})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `409`
  * Other Info: ``
* URL: http://api:8080/api/itens-estoque/
  * Node Name: `http://api:8080/api/itens-estoque/ ()({codigo,nome,tipo,preco,saldoInicial})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `400`
  * Other Info: ``
* URL: http://api:8080/api/itens-estoque/id/ajustes
  * Node Name: `http://api:8080/api/itens-estoque/id/ajustes ()({novoSaldo,motivo})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/itens-estoque/id/ajustes/
  * Node Name: `http://api:8080/api/itens-estoque/id/ajustes/ ()({novoSaldo,motivo})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/itens-estoque/id/entradas
  * Node Name: `http://api:8080/api/itens-estoque/id/entradas ()({quantidade})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/itens-estoque/id/entradas/
  * Node Name: `http://api:8080/api/itens-estoque/id/entradas/ ()({quantidade})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico
  * Node Name: `http://api:8080/api/ordens-servico ()({documentoCliente,veiculo:{placa,marca,modelo,ano},servicos:[{id,quantidade}],pecas:[{id,quantidade}]})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `400`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/
  * Node Name: `http://api:8080/api/ordens-servico/ ()({documentoCliente,veiculo:{placa,marca,modelo,ano},servicos:[{id,quantidade}],pecas:[{id,quantidade}]})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `400`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/diagnostico
  * Node Name: `http://api:8080/api/ordens-servico/id/diagnostico`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/diagnostico/
  * Node Name: `http://api:8080/api/ordens-servico/id/diagnostico/`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/encerramento-sem-execucao
  * Node Name: `http://api:8080/api/ordens-servico/id/encerramento-sem-execucao`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/encerramento-sem-execucao/
  * Node Name: `http://api:8080/api/ordens-servico/id/encerramento-sem-execucao/`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/entrega
  * Node Name: `http://api:8080/api/ordens-servico/id/entrega`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/entrega/
  * Node Name: `http://api:8080/api/ordens-servico/id/entrega/`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/finalizacao
  * Node Name: `http://api:8080/api/ordens-servico/id/finalizacao`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/finalizacao/
  * Node Name: `http://api:8080/api/ordens-servico/id/finalizacao/`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/orcamento
  * Node Name: `http://api:8080/api/ordens-servico/id/orcamento`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/orcamento/
  * Node Name: `http://api:8080/api/ordens-servico/id/orcamento/`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/pecas
  * Node Name: `http://api:8080/api/ordens-servico/id/pecas ()({id,quantidade})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/pecas/
  * Node Name: `http://api:8080/api/ordens-servico/id/pecas/ ()({id,quantidade})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/servicos
  * Node Name: `http://api:8080/api/ordens-servico/id/servicos ()({id,quantidade})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id/servicos/
  * Node Name: `http://api:8080/api/ordens-servico/id/servicos/ ()({id,quantidade})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/servicos
  * Node Name: `http://api:8080/api/servicos ()({nome,descricao,preco})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `400`
  * Other Info: ``
* URL: http://api:8080/api/servicos
  * Node Name: `http://api:8080/api/servicos ()({nome,descricao,preco})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `409`
  * Other Info: ``
* URL: http://api:8080/api/servicos/
  * Node Name: `http://api:8080/api/servicos/ ()({nome,descricao,preco})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `409`
  * Other Info: ``
* URL: http://api:8080/api/veiculos
  * Node Name: `http://api:8080/api/veiculos ()({clienteId,placa,marca,modelo,ano})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `400`
  * Other Info: ``
* URL: http://api:8080/api/veiculos/
  * Node Name: `http://api:8080/api/veiculos/ ()({clienteId,placa,marca,modelo,ano})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `400`
  * Other Info: ``
* URL: http://api:8080/computeMetadata/v1/
  * Node Name: `http://api:8080/computeMetadata/v1/ ()({documento})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/latest/meta-data/
  * Node Name: `http://api:8080/latest/meta-data/ ()({documento})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/metadata/instance
  * Node Name: `http://api:8080/metadata/instance ()({documento})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/metadata/v1
  * Node Name: `http://api:8080/metadata/v1 ()({documento})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/opc/v1/instance/
  * Node Name: `http://api:8080/opc/v1/instance/ ()({documento})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/opc/v2/instance/
  * Node Name: `http://api:8080/opc/v2/instance/ ()({documento})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/openstack/latest/meta_data.json
  * Node Name: `http://api:8080/openstack/latest/meta_data.json ()({documento})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/clientes/id
  * Node Name: `http://api:8080/api/clientes/id ()({nome,email,telefone})`
  * Method: `PUT`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/clientes/id/
  * Node Name: `http://api:8080/api/clientes/id/ ()({nome,email,telefone})`
  * Method: `PUT`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/itens-estoque/id
  * Node Name: `http://api:8080/api/itens-estoque/id ()({nome,tipo,preco})`
  * Method: `PUT`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/itens-estoque/id/
  * Node Name: `http://api:8080/api/itens-estoque/id/ ()({nome,tipo,preco})`
  * Method: `PUT`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/servicos/id
  * Node Name: `http://api:8080/api/servicos/id ()({nome,descricao,preco})`
  * Method: `PUT`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/servicos/id/
  * Node Name: `http://api:8080/api/servicos/id/ ()({nome,descricao,preco})`
  * Method: `PUT`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/veiculos/id
  * Node Name: `http://api:8080/api/veiculos/id ()({marca,modelo,ano})`
  * Method: `PUT`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``
* URL: http://api:8080/api/veiculos/id/
  * Node Name: `http://api:8080/api/veiculos/id/ ()({marca,modelo,ano})`
  * Method: `PUT`
  * Parameter: ``
  * Attack: ``
  * Evidence: `404`
  * Other Info: ``


Instances: 126

### Solution



### Reference



#### CWE Id: [ 388 ](https://cwe.mitre.org/data/definitions/388.html)


#### WASC Id: 20

#### Source ID: 4

### [ Non-Storable Content ](https://www.zaproxy.org/docs/alerts/10049/)



##### Informational (Medium)

### Description

The response contents are not storable by caching components such as proxy servers. If the response does not contain sensitive, personal or user-specific information, it may benefit from being stored and cached, to improve performance.

* URL: http://api:8080/api/clientes/id
  * Node Name: `http://api:8080/api/clientes/id`
  * Method: `DELETE`
  * Parameter: ``
  * Attack: ``
  * Evidence: `DELETE `
  * Other Info: ``
* URL: http://api:8080/api/itens-estoque%3Fpagina=1&tamanho=20
  * Node Name: `http://api:8080/api/itens-estoque (pagina,tamanho)`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `no-store`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico%3Fstatus=status&pagina=1&tamanho=20
  * Node Name: `http://api:8080/api/ordens-servico (pagina,status,tamanho)`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `no-store`
  * Other Info: ``
* URL: http://api:8080/api/ordens-servico/id
  * Node Name: `http://api:8080/api/ordens-servico/id`
  * Method: `GET`
  * Parameter: ``
  * Attack: ``
  * Evidence: `no-store`
  * Other Info: ``
* URL: http://api:8080/api/auth/login
  * Node Name: `http://api:8080/api/auth/login ()({email,senha})`
  * Method: `POST`
  * Parameter: ``
  * Attack: ``
  * Evidence: `no-store`
  * Other Info: ``

Instances: Systemic


### Solution

The content may be marked as storable by ensuring that the following conditions are satisfied:
The request method must be understood by the cache and defined as being cacheable ("GET", "HEAD", and "POST" are currently defined as cacheable)
The response status code must be understood by the cache (one of the 1XX, 2XX, 3XX, 4XX, or 5XX response classes are generally understood)
The "no-store" cache directive must not appear in the request or response header fields
For caching by "shared" caches such as "proxy" caches, the "private" response directive must not appear in the response
For caching by "shared" caches such as "proxy" caches, the "Authorization" header field must not appear in the request, unless the response explicitly allows it (using one of the "must-revalidate", "public", or "s-maxage" Cache-Control response directives)
In addition to the conditions above, at least one of the following conditions must also be satisfied by the response:
It must contain an "Expires" header field
It must contain a "max-age" response directive
For "shared" caches such as "proxy" caches, it must contain a "s-maxage" response directive
It must contain a "Cache Control Extension" that allows it to be cached
It must have a status code that is defined as cacheable by default (200, 203, 204, 206, 300, 301, 404, 405, 410, 414, 501).

### Reference


* [ https://datatracker.ietf.org/doc/html/rfc7234 ](https://datatracker.ietf.org/doc/html/rfc7234)
* [ https://datatracker.ietf.org/doc/html/rfc7231 ](https://datatracker.ietf.org/doc/html/rfc7231)
* [ https://www.w3.org/Protocols/rfc2616/rfc2616-sec13.html ](https://www.w3.org/Protocols/rfc2616/rfc2616-sec13.html)


#### CWE Id: [ 524 ](https://cwe.mitre.org/data/definitions/524.html)


#### WASC Id: 13

#### Source ID: 3


