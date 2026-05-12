const express = require('express');

const app = express();

const operators = [
    {
        id: 1,
        name: "Alex"
    },
    {
        id: 2,
        name: "Maria"
    }
];

app.get('/operators', (req, res) => {
    res.json(operators);
});

app.listen(5002, () => {
    console.log('Operators service started');
});