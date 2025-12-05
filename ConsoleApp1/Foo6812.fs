namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6812 =
    | Foo of Foo6811
    | Bar

[<RequireQualifiedAccess>]
module Foo6812 =
    let foo: Foo6812 = Foo6812.Foo Foo6811.foo

    let tryGetFoo (foo: Foo6812) : Foo6811 option =
        match foo with
        | Foo6812.Foo foo -> Some foo
        | Foo6812.Bar -> None
