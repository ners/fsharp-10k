namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6751 =
    | Foo of Foo6750
    | Bar

[<RequireQualifiedAccess>]
module Foo6751 =
    let foo: Foo6751 = Foo6751.Foo Foo6750.foo

    let tryGetFoo (foo: Foo6751) : Foo6750 option =
        match foo with
        | Foo6751.Foo foo -> Some foo
        | Foo6751.Bar -> None
