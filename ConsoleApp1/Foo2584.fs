namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2584 =
    | Foo of Foo2583
    | Bar

[<RequireQualifiedAccess>]
module Foo2584 =
    let foo: Foo2584 = Foo2584.Foo Foo2583.foo

    let tryGetFoo (foo: Foo2584) : Foo2583 option =
        match foo with
        | Foo2584.Foo foo -> Some foo
        | Foo2584.Bar -> None
