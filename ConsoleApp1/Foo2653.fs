namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2653 =
    | Foo of Foo2652
    | Bar

[<RequireQualifiedAccess>]
module Foo2653 =
    let foo: Foo2653 = Foo2653.Foo Foo2652.foo

    let tryGetFoo (foo: Foo2653) : Foo2652 option =
        match foo with
        | Foo2653.Foo foo -> Some foo
        | Foo2653.Bar -> None
