namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6589 =
    | Foo of Foo6588
    | Bar

[<RequireQualifiedAccess>]
module Foo6589 =
    let foo: Foo6589 = Foo6589.Foo Foo6588.foo

    let tryGetFoo (foo: Foo6589) : Foo6588 option =
        match foo with
        | Foo6589.Foo foo -> Some foo
        | Foo6589.Bar -> None
