namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2495 =
    | Foo of Foo2494
    | Bar

[<RequireQualifiedAccess>]
module Foo2495 =
    let foo: Foo2495 = Foo2495.Foo Foo2494.foo

    let tryGetFoo (foo: Foo2495) : Foo2494 option =
        match foo with
        | Foo2495.Foo foo -> Some foo
        | Foo2495.Bar -> None
