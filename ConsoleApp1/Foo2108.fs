namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2108 =
    | Foo of Foo2107
    | Bar

[<RequireQualifiedAccess>]
module Foo2108 =
    let foo: Foo2108 = Foo2108.Foo Foo2107.foo

    let tryGetFoo (foo: Foo2108) : Foo2107 option =
        match foo with
        | Foo2108.Foo foo -> Some foo
        | Foo2108.Bar -> None
