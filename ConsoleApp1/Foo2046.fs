namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2046 =
    | Foo of Foo2045
    | Bar

[<RequireQualifiedAccess>]
module Foo2046 =
    let foo: Foo2046 = Foo2046.Foo Foo2045.foo

    let tryGetFoo (foo: Foo2046) : Foo2045 option =
        match foo with
        | Foo2046.Foo foo -> Some foo
        | Foo2046.Bar -> None
