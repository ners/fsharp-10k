namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2469 =
    | Foo of Foo2468
    | Bar

[<RequireQualifiedAccess>]
module Foo2469 =
    let foo: Foo2469 = Foo2469.Foo Foo2468.foo

    let tryGetFoo (foo: Foo2469) : Foo2468 option =
        match foo with
        | Foo2469.Foo foo -> Some foo
        | Foo2469.Bar -> None
