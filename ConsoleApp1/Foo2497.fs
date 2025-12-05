namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2497 =
    | Foo of Foo2496
    | Bar

[<RequireQualifiedAccess>]
module Foo2497 =
    let foo: Foo2497 = Foo2497.Foo Foo2496.foo

    let tryGetFoo (foo: Foo2497) : Foo2496 option =
        match foo with
        | Foo2497.Foo foo -> Some foo
        | Foo2497.Bar -> None
