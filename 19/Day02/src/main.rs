use std::fs;

fn main() {
    let input = fs::read_to_string("input.txt").unwrap();

    let mut mem: Vec<usize> = input
    .trim()
    .split(',')
    .map(|s| s.parse().unwrap())
    .collect();

    mem[1] = 12;
    mem[2] = 2;

    
    for i in 0..100{
        for j in 0..100{
            let mut clone = mem.clone();
            clone[1] = i;
            clone[2] = j;
            let res = searching(clone);
            if res == 19690720{ println!("{}", 100 * i + j); return}
        }
    }
    
    
}
fn searching(mut mem: Vec<usize>) -> u64{
    let mut ip = 0;
    loop{
        match mem[ip]{
            1 => {
                let dst = mem[ip + 3];
                let src1 = mem[ip + 1];
                let src2 = mem[ip + 2];
                mem[dst] = mem[src1] + mem[src2];
                ip += 4;
            }
            
            2 => {
                let dst = mem[ip + 3];
                let src1 = mem[ip + 1];
                let src2 = mem[ip + 2];
                mem[dst] = mem[src1] * mem[src2];

                ip += 4;
            }

            99 => {
                return mem[0] as u64;
            }

            _ => panic!("error at pos {ip} number {}", mem[ip])
        }
    }

}