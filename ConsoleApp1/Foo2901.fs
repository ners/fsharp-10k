namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2901 =
    | Foo of Foo2900
    | Bar

[<RequireQualifiedAccess>]
module Foo2901 =
    let foo: Foo2901 = Foo2901.Foo Foo2900.foo

    let tryGetFoo (foo: Foo2901) : Foo2900 option =
        match foo with
        | Foo2901.Foo foo -> Some foo
        | Foo2901.Bar -> None
