namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6097 =
    | Foo of Foo6096
    | Bar

[<RequireQualifiedAccess>]
module Foo6097 =
    let foo: Foo6097 = Foo6097.Foo Foo6096.foo

    let tryGetFoo (foo: Foo6097) : Foo6096 option =
        match foo with
        | Foo6097.Foo foo -> Some foo
        | Foo6097.Bar -> None
