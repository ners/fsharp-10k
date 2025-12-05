namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6811 =
    | Foo of Foo6810
    | Bar

[<RequireQualifiedAccess>]
module Foo6811 =
    let foo: Foo6811 = Foo6811.Foo Foo6810.foo

    let tryGetFoo (foo: Foo6811) : Foo6810 option =
        match foo with
        | Foo6811.Foo foo -> Some foo
        | Foo6811.Bar -> None
