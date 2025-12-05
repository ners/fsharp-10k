namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6601 =
    | Foo of Foo6600
    | Bar

[<RequireQualifiedAccess>]
module Foo6601 =
    let foo: Foo6601 = Foo6601.Foo Foo6600.foo

    let tryGetFoo (foo: Foo6601) : Foo6600 option =
        match foo with
        | Foo6601.Foo foo -> Some foo
        | Foo6601.Bar -> None
