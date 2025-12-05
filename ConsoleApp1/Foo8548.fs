namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8548 =
    | Foo of Foo8547
    | Bar

[<RequireQualifiedAccess>]
module Foo8548 =
    let foo: Foo8548 = Foo8548.Foo Foo8547.foo

    let tryGetFoo (foo: Foo8548) : Foo8547 option =
        match foo with
        | Foo8548.Foo foo -> Some foo
        | Foo8548.Bar -> None
