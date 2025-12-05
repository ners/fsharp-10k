namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6131 =
    | Foo of Foo6130
    | Bar

[<RequireQualifiedAccess>]
module Foo6131 =
    let foo: Foo6131 = Foo6131.Foo Foo6130.foo

    let tryGetFoo (foo: Foo6131) : Foo6130 option =
        match foo with
        | Foo6131.Foo foo -> Some foo
        | Foo6131.Bar -> None
