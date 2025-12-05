namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2091 =
    | Foo of Foo2090
    | Bar

[<RequireQualifiedAccess>]
module Foo2091 =
    let foo: Foo2091 = Foo2091.Foo Foo2090.foo

    let tryGetFoo (foo: Foo2091) : Foo2090 option =
        match foo with
        | Foo2091.Foo foo -> Some foo
        | Foo2091.Bar -> None
