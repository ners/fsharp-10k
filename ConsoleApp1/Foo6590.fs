namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6590 =
    | Foo of Foo6589
    | Bar

[<RequireQualifiedAccess>]
module Foo6590 =
    let foo: Foo6590 = Foo6590.Foo Foo6589.foo

    let tryGetFoo (foo: Foo6590) : Foo6589 option =
        match foo with
        | Foo6590.Foo foo -> Some foo
        | Foo6590.Bar -> None
