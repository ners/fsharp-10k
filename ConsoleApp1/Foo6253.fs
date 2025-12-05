namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6253 =
    | Foo of Foo6252
    | Bar

[<RequireQualifiedAccess>]
module Foo6253 =
    let foo: Foo6253 = Foo6253.Foo Foo6252.foo

    let tryGetFoo (foo: Foo6253) : Foo6252 option =
        match foo with
        | Foo6253.Foo foo -> Some foo
        | Foo6253.Bar -> None
