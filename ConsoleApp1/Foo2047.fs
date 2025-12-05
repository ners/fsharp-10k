namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2047 =
    | Foo of Foo2046
    | Bar

[<RequireQualifiedAccess>]
module Foo2047 =
    let foo: Foo2047 = Foo2047.Foo Foo2046.foo

    let tryGetFoo (foo: Foo2047) : Foo2046 option =
        match foo with
        | Foo2047.Foo foo -> Some foo
        | Foo2047.Bar -> None
