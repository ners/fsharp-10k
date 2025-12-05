namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2463 =
    | Foo of Foo2462
    | Bar

[<RequireQualifiedAccess>]
module Foo2463 =
    let foo: Foo2463 = Foo2463.Foo Foo2462.foo

    let tryGetFoo (foo: Foo2463) : Foo2462 option =
        match foo with
        | Foo2463.Foo foo -> Some foo
        | Foo2463.Bar -> None
