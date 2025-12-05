namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6132 =
    | Foo of Foo6131
    | Bar

[<RequireQualifiedAccess>]
module Foo6132 =
    let foo: Foo6132 = Foo6132.Foo Foo6131.foo

    let tryGetFoo (foo: Foo6132) : Foo6131 option =
        match foo with
        | Foo6132.Foo foo -> Some foo
        | Foo6132.Bar -> None
