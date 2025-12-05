namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2550 =
    | Foo of Foo2549
    | Bar

[<RequireQualifiedAccess>]
module Foo2550 =
    let foo: Foo2550 = Foo2550.Foo Foo2549.foo

    let tryGetFoo (foo: Foo2550) : Foo2549 option =
        match foo with
        | Foo2550.Foo foo -> Some foo
        | Foo2550.Bar -> None
