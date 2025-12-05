namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6065 =
    | Foo of Foo6064
    | Bar

[<RequireQualifiedAccess>]
module Foo6065 =
    let foo: Foo6065 = Foo6065.Foo Foo6064.foo

    let tryGetFoo (foo: Foo6065) : Foo6064 option =
        match foo with
        | Foo6065.Foo foo -> Some foo
        | Foo6065.Bar -> None
