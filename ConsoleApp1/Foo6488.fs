namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6488 =
    | Foo of Foo6487
    | Bar

[<RequireQualifiedAccess>]
module Foo6488 =
    let foo: Foo6488 = Foo6488.Foo Foo6487.foo

    let tryGetFoo (foo: Foo6488) : Foo6487 option =
        match foo with
        | Foo6488.Foo foo -> Some foo
        | Foo6488.Bar -> None
