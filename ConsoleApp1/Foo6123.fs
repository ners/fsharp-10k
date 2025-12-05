namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6123 =
    | Foo of Foo6122
    | Bar

[<RequireQualifiedAccess>]
module Foo6123 =
    let foo: Foo6123 = Foo6123.Foo Foo6122.foo

    let tryGetFoo (foo: Foo6123) : Foo6122 option =
        match foo with
        | Foo6123.Foo foo -> Some foo
        | Foo6123.Bar -> None
