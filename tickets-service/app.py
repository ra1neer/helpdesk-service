from flask import Flask, jsonify

app = Flask(__name__)

tickets = [
    {
        "id": 1,
        "title": "VPN issue"
    }
]

@app.route('/tickets')
def get_tickets():
    return jsonify(tickets)

app.run(port=5001)