namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6011 =
    | Foo of Foo6010
    | Bar

[<RequireQualifiedAccess>]
module Foo6011 =
    let foo: Foo6011 = Foo6011.Foo Foo6010.foo

    let tryGetFoo (foo: Foo6011) : Foo6010 option =
        match foo with
        | Foo6011.Foo foo -> Some foo
        | Foo6011.Bar -> None
