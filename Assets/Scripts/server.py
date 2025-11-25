# iot_dummy_server.py
from flask import Flask, jsonify
import csv
from datetime import datetime

app = Flask(__name__)

planting = False
plantedTime = datetime.min

# def read_csv_to_dict(filename):
#     data = []
#     with open(filename, mode='r', newline='', encoding='utf-8') as file:
#         reader = csv.DictReader(file)
#         for row in reader:
#             data.append(row)
#     return data

def get_iot_data():
    csv_file = 'C:/Users/LENOVO/Documents/Kuliah/Skripsi/DataPulse.csv'
    data = []

    with open(csv_file, newline='', encoding='utf-8') as f:
        for _ in range(8):
            next(f)

        reader = csv.DictReader(f)
        for row in reader:
            data.append({
                'Planting': planting,
                'PlantedTime': plantedTime.strftime("%Y-%m-%d %H:%M:%S"),
                'CreatedAt': row['CreatedAt'],
                'Temperature': float(row['Temperature']),
                'LightLux': float(row['LightLux']),
                'HumidityRh': float(row['HumidityRh']),
                'AirPressure': float(row['AirPressure']),
                'Vpd': float(row['Vpd']),
                'Co2': int(row['Co2'])
            })

    return data

current_iteration = 0

@app.route('/data', methods=['GET'])
def get_data():
    global current_iteration
    data = get_iot_data()
    number_of_data = len(data)

    returned_data = data[current_iteration]

    current_iteration += 1

    if current_iteration >= number_of_data:
        current_iteration = 0
    
    return jsonify(returned_data)


@app.route('/reset', methods=['POST'])
def reset():
    global planting, plantedTime
    planting = False
    plantedTime = datetime.min
    return "Success!", 200

@app.route('/add-bokchoy', methods=['POST'])
def add_bokchoy():
    global planting, plantedTime
    planting = True
    plantedTime = datetime.now()
    return "Success!", 200

if __name__ == '__main__':
    app.run(host='0.0.0.0', port=5000)
