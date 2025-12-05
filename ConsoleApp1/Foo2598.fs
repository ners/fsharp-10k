namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2598 =
    | Foo of Foo2597
    | Bar

[<RequireQualifiedAccess>]
module Foo2598 =
    let foo: Foo2598 = Foo2598.Foo Foo2597.foo

    let tryGetFoo (foo: Foo2598) : Foo2597 option =
        match foo with
        | Foo2598.Foo foo -> Some foo
        | Foo2598.Bar -> None
