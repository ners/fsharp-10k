namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2048 =
    | Foo of Foo2047
    | Bar

[<RequireQualifiedAccess>]
module Foo2048 =
    let foo: Foo2048 = Foo2048.Foo Foo2047.foo

    let tryGetFoo (foo: Foo2048) : Foo2047 option =
        match foo with
        | Foo2048.Foo foo -> Some foo
        | Foo2048.Bar -> None
