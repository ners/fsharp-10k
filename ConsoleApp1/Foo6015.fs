namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6015 =
    | Foo of Foo6014
    | Bar

[<RequireQualifiedAccess>]
module Foo6015 =
    let foo: Foo6015 = Foo6015.Foo Foo6014.foo

    let tryGetFoo (foo: Foo6015) : Foo6014 option =
        match foo with
        | Foo6015.Foo foo -> Some foo
        | Foo6015.Bar -> None
