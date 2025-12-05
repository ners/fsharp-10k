namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6012 =
    | Foo of Foo6011
    | Bar

[<RequireQualifiedAccess>]
module Foo6012 =
    let foo: Foo6012 = Foo6012.Foo Foo6011.foo

    let tryGetFoo (foo: Foo6012) : Foo6011 option =
        match foo with
        | Foo6012.Foo foo -> Some foo
        | Foo6012.Bar -> None
