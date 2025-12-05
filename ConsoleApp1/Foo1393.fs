namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1393 =
    | Foo of Foo1392
    | Bar

[<RequireQualifiedAccess>]
module Foo1393 =
    let foo: Foo1393 = Foo1393.Foo Foo1392.foo

    let tryGetFoo (foo: Foo1393) : Foo1392 option =
        match foo with
        | Foo1393.Foo foo -> Some foo
        | Foo1393.Bar -> None
