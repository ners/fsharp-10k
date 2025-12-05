namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2658 =
    | Foo of Foo2657
    | Bar

[<RequireQualifiedAccess>]
module Foo2658 =
    let foo: Foo2658 = Foo2658.Foo Foo2657.foo

    let tryGetFoo (foo: Foo2658) : Foo2657 option =
        match foo with
        | Foo2658.Foo foo -> Some foo
        | Foo2658.Bar -> None
