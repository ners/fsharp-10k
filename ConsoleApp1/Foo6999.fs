namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6999 =
    | Foo of Foo6998
    | Bar

[<RequireQualifiedAccess>]
module Foo6999 =
    let foo: Foo6999 = Foo6999.Foo Foo6998.foo

    let tryGetFoo (foo: Foo6999) : Foo6998 option =
        match foo with
        | Foo6999.Foo foo -> Some foo
        | Foo6999.Bar -> None
