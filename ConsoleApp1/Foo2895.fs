namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2895 =
    | Foo of Foo2894
    | Bar

[<RequireQualifiedAccess>]
module Foo2895 =
    let foo: Foo2895 = Foo2895.Foo Foo2894.foo

    let tryGetFoo (foo: Foo2895) : Foo2894 option =
        match foo with
        | Foo2895.Foo foo -> Some foo
        | Foo2895.Bar -> None
