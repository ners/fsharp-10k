namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2696 =
    | Foo of Foo2695
    | Bar

[<RequireQualifiedAccess>]
module Foo2696 =
    let foo: Foo2696 = Foo2696.Foo Foo2695.foo

    let tryGetFoo (foo: Foo2696) : Foo2695 option =
        match foo with
        | Foo2696.Foo foo -> Some foo
        | Foo2696.Bar -> None
