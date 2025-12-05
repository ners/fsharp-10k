namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6261 =
    | Foo of Foo6260
    | Bar

[<RequireQualifiedAccess>]
module Foo6261 =
    let foo: Foo6261 = Foo6261.Foo Foo6260.foo

    let tryGetFoo (foo: Foo6261) : Foo6260 option =
        match foo with
        | Foo6261.Foo foo -> Some foo
        | Foo6261.Bar -> None
