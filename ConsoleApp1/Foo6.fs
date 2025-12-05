namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6 =
    | Foo of Foo5
    | Bar

[<RequireQualifiedAccess>]
module Foo6 =
    let foo: Foo6 = Foo6.Foo Foo5.foo

    let tryGetFoo (foo: Foo6) : Foo5 option =
        match foo with
        | Foo6.Foo foo -> Some foo
        | Foo6.Bar -> None
