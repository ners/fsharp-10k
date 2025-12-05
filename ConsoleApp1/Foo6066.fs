namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6066 =
    | Foo of Foo6065
    | Bar

[<RequireQualifiedAccess>]
module Foo6066 =
    let foo: Foo6066 = Foo6066.Foo Foo6065.foo

    let tryGetFoo (foo: Foo6066) : Foo6065 option =
        match foo with
        | Foo6066.Foo foo -> Some foo
        | Foo6066.Bar -> None
