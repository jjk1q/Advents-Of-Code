use std::fs;

fn main() {
    let input = fs::read_to_string("input.txt").unwrap();
    let lines: Vec<&str> = input.lines().collect();
    let mut sum = 0;
    for group in lines.chunks(3){
        sum += find_duplicate(group);
    }

    println!("{sum}");
}

fn find_duplicate(group: &[&str ]) -> u32{
    let b = false;
    for c in group[0].chars(){
        if(group[1].contains(c) && group[2].contains(c)){
            if c >= 'a' {return c as u32 - 'a' as u32 + 1;}
            else { return c as u32 - 'A' as u32 + 27;}
        }
    }
    0
}
