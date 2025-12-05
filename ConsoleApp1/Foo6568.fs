namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6568 =
    | Foo of Foo6567
    | Bar

[<RequireQualifiedAccess>]
module Foo6568 =
    let foo: Foo6568 = Foo6568.Foo Foo6567.foo

    let tryGetFoo (foo: Foo6568) : Foo6567 option =
        match foo with
        | Foo6568.Foo foo -> Some foo
        | Foo6568.Bar -> None
