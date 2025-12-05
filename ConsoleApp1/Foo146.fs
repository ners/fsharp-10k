namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo146 =
    | Foo of Foo145
    | Bar

[<RequireQualifiedAccess>]
module Foo146 =
    let foo: Foo146 = Foo146.Foo Foo145.foo

    let tryGetFoo (foo: Foo146) : Foo145 option =
        match foo with
        | Foo146.Foo foo -> Some foo
        | Foo146.Bar -> None
