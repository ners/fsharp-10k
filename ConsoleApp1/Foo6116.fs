namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6116 =
    | Foo of Foo6115
    | Bar

[<RequireQualifiedAccess>]
module Foo6116 =
    let foo: Foo6116 = Foo6116.Foo Foo6115.foo

    let tryGetFoo (foo: Foo6116) : Foo6115 option =
        match foo with
        | Foo6116.Foo foo -> Some foo
        | Foo6116.Bar -> None
