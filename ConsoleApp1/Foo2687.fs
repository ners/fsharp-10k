namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2687 =
    | Foo of Foo2686
    | Bar

[<RequireQualifiedAccess>]
module Foo2687 =
    let foo: Foo2687 = Foo2687.Foo Foo2686.foo

    let tryGetFoo (foo: Foo2687) : Foo2686 option =
        match foo with
        | Foo2687.Foo foo -> Some foo
        | Foo2687.Bar -> None
