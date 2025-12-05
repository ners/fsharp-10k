namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6402 =
    | Foo of Foo6401
    | Bar

[<RequireQualifiedAccess>]
module Foo6402 =
    let foo: Foo6402 = Foo6402.Foo Foo6401.foo

    let tryGetFoo (foo: Foo6402) : Foo6401 option =
        match foo with
        | Foo6402.Foo foo -> Some foo
        | Foo6402.Bar -> None
