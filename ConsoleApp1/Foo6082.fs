namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6082 =
    | Foo of Foo6081
    | Bar

[<RequireQualifiedAccess>]
module Foo6082 =
    let foo: Foo6082 = Foo6082.Foo Foo6081.foo

    let tryGetFoo (foo: Foo6082) : Foo6081 option =
        match foo with
        | Foo6082.Foo foo -> Some foo
        | Foo6082.Bar -> None
