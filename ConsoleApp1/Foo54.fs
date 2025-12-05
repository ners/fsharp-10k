namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo54 =
    | Foo of Foo53
    | Bar

[<RequireQualifiedAccess>]
module Foo54 =
    let foo: Foo54 = Foo54.Foo Foo53.foo

    let tryGetFoo (foo: Foo54) : Foo53 option =
        match foo with
        | Foo54.Foo foo -> Some foo
        | Foo54.Bar -> None
