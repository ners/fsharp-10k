namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6098 =
    | Foo of Foo6097
    | Bar

[<RequireQualifiedAccess>]
module Foo6098 =
    let foo: Foo6098 = Foo6098.Foo Foo6097.foo

    let tryGetFoo (foo: Foo6098) : Foo6097 option =
        match foo with
        | Foo6098.Foo foo -> Some foo
        | Foo6098.Bar -> None
