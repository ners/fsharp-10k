namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6087 =
    | Foo of Foo6086
    | Bar

[<RequireQualifiedAccess>]
module Foo6087 =
    let foo: Foo6087 = Foo6087.Foo Foo6086.foo

    let tryGetFoo (foo: Foo6087) : Foo6086 option =
        match foo with
        | Foo6087.Foo foo -> Some foo
        | Foo6087.Bar -> None
