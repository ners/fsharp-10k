namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6292 =
    | Foo of Foo6291
    | Bar

[<RequireQualifiedAccess>]
module Foo6292 =
    let foo: Foo6292 = Foo6292.Foo Foo6291.foo

    let tryGetFoo (foo: Foo6292) : Foo6291 option =
        match foo with
        | Foo6292.Foo foo -> Some foo
        | Foo6292.Bar -> None
