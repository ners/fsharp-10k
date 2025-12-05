namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8052 =
    | Foo of Foo8051
    | Bar

[<RequireQualifiedAccess>]
module Foo8052 =
    let foo: Foo8052 = Foo8052.Foo Foo8051.foo

    let tryGetFoo (foo: Foo8052) : Foo8051 option =
        match foo with
        | Foo8052.Foo foo -> Some foo
        | Foo8052.Bar -> None
