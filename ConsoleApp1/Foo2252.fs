namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2252 =
    | Foo of Foo2251
    | Bar

[<RequireQualifiedAccess>]
module Foo2252 =
    let foo: Foo2252 = Foo2252.Foo Foo2251.foo

    let tryGetFoo (foo: Foo2252) : Foo2251 option =
        match foo with
        | Foo2252.Foo foo -> Some foo
        | Foo2252.Bar -> None
