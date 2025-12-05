namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6000 =
    | Foo of Foo5999
    | Bar

[<RequireQualifiedAccess>]
module Foo6000 =
    let foo: Foo6000 = Foo6000.Foo Foo5999.foo

    let tryGetFoo (foo: Foo6000) : Foo5999 option =
        match foo with
        | Foo6000.Foo foo -> Some foo
        | Foo6000.Bar -> None
