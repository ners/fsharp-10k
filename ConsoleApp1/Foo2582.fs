namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2582 =
    | Foo of Foo2581
    | Bar

[<RequireQualifiedAccess>]
module Foo2582 =
    let foo: Foo2582 = Foo2582.Foo Foo2581.foo

    let tryGetFoo (foo: Foo2582) : Foo2581 option =
        match foo with
        | Foo2582.Foo foo -> Some foo
        | Foo2582.Bar -> None
