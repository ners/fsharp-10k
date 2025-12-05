namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2281 =
    | Foo of Foo2280
    | Bar

[<RequireQualifiedAccess>]
module Foo2281 =
    let foo: Foo2281 = Foo2281.Foo Foo2280.foo

    let tryGetFoo (foo: Foo2281) : Foo2280 option =
        match foo with
        | Foo2281.Foo foo -> Some foo
        | Foo2281.Bar -> None
