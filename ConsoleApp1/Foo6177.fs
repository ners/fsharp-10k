namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6177 =
    | Foo of Foo6176
    | Bar

[<RequireQualifiedAccess>]
module Foo6177 =
    let foo: Foo6177 = Foo6177.Foo Foo6176.foo

    let tryGetFoo (foo: Foo6177) : Foo6176 option =
        match foo with
        | Foo6177.Foo foo -> Some foo
        | Foo6177.Bar -> None
