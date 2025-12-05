namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6204 =
    | Foo of Foo6203
    | Bar

[<RequireQualifiedAccess>]
module Foo6204 =
    let foo: Foo6204 = Foo6204.Foo Foo6203.foo

    let tryGetFoo (foo: Foo6204) : Foo6203 option =
        match foo with
        | Foo6204.Foo foo -> Some foo
        | Foo6204.Bar -> None
