namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6342 =
    | Foo of Foo6341
    | Bar

[<RequireQualifiedAccess>]
module Foo6342 =
    let foo: Foo6342 = Foo6342.Foo Foo6341.foo

    let tryGetFoo (foo: Foo6342) : Foo6341 option =
        match foo with
        | Foo6342.Foo foo -> Some foo
        | Foo6342.Bar -> None
