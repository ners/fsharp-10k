namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2113 =
    | Foo of Foo2112
    | Bar

[<RequireQualifiedAccess>]
module Foo2113 =
    let foo: Foo2113 = Foo2113.Foo Foo2112.foo

    let tryGetFoo (foo: Foo2113) : Foo2112 option =
        match foo with
        | Foo2113.Foo foo -> Some foo
        | Foo2113.Bar -> None
