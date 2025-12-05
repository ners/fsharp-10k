namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2474 =
    | Foo of Foo2473
    | Bar

[<RequireQualifiedAccess>]
module Foo2474 =
    let foo: Foo2474 = Foo2474.Foo Foo2473.foo

    let tryGetFoo (foo: Foo2474) : Foo2473 option =
        match foo with
        | Foo2474.Foo foo -> Some foo
        | Foo2474.Bar -> None
