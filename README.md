# Batch Scheduling Data Generator for Flexible Flow Shop (FFS)

## Overview
This program is developed to generate experimental data for batch scheduling problems in **Flexible Flow Shop (FFS)** environments.  
It implements a **heuristic algorithm based on Lagrangian relaxation** to determine:
- Number of batches  
- Batch sizes  
- Reference stage  
- Scheduling decisions across multiple machines  

The program is designed to be **user-friendly, flexible, and reusable**, supporting both reproducibility and further research.

---

## Features
- Define input ranges:
  - Number of jobs
  - Number of stages
  - Machines per stage
  - Processing times
  - Setup times
  - Common due dates
- Automatic generation of **metadata**, including:
  - Decision variables
  - Scheduling results
  - Performance indicators (total actual flow time, effectiveness vs. benchmark)
- Built-in capability to compare results with benchmark solutions
- Transparent and reproducible for academic research

---

## Usage
1. Clone or download this repository.  
2. Open the project in your preferred C# IDE (e.g., Visual Studio, Rider).  
3. Define input parameters in the configuration file or program arguments.  
4. Run the program to generate metadata outputs in structured format (Excel/CSV).  
5. Use the generated data for validation, benchmarking, or developing alternative scheduling algorithms.

---

## Applications
- Replication of experiments reported in the article:  
  *“A Batch Scheduling Model for Flexible Flow Shops to Minimize Total Actual Flow Time”*  
- Testing new heuristics, metaheuristics, or hybrid algorithms  
- Benchmarking algorithm performance under various FFS conditions  

---

## License
- **Source code** is licensed under the [MIT License](https://opensource.org/licenses/MIT).  
- **Dataset and documentation** are licensed under [CC-BY 4.0](https://creativecommons.org/licenses/by/4.0/).  

© 2025 Rinto Yusriski, Mohammad Mi’Radj Isnaini, Suprayogi, Sri Raharno, Kim Hua Tan, Abdul Hakim Halim.
