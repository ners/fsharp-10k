namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2279 =
    | Foo of Foo2278
    | Bar

[<RequireQualifiedAccess>]
module Foo2279 =
    let foo: Foo2279 = Foo2279.Foo Foo2278.foo

    let tryGetFoo (foo: Foo2279) : Foo2278 option =
        match foo with
        | Foo2279.Foo foo -> Some foo
        | Foo2279.Bar -> None
