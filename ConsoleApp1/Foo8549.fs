namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8549 =
    | Foo of Foo8548
    | Bar

[<RequireQualifiedAccess>]
module Foo8549 =
    let foo: Foo8549 = Foo8549.Foo Foo8548.foo

    let tryGetFoo (foo: Foo8549) : Foo8548 option =
        match foo with
        | Foo8549.Foo foo -> Some foo
        | Foo8549.Bar -> None
