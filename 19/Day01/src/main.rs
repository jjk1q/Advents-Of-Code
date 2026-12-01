use std::fs;

fn main() {
    let input = fs::read_to_string("input.txt").unwrap();

    let mut gavno: Vec<u32> = Vec::new();
    for line in input.lines() {
        let mass: u32 = line.parse().unwrap();
        gavno.push(mass);
    }

    let fuel = repeat_calculating_fuel(gavno);
    println!("{fuel}");
}


fn calculate_fuel(mut n: u32) -> u32{
    n = n / 3 -2;
    n
}

fn repeat_calculating_fuel(list: Vec<u32>) -> u32{
    let mut sum = 0;
    for mut i in list{
        while(i > 8){
            i = calculate_fuel(i);
            sum += i;
        }
    }
    sum
}