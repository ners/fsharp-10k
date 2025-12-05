namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6943 =
    | Foo of Foo6942
    | Bar

[<RequireQualifiedAccess>]
module Foo6943 =
    let foo: Foo6943 = Foo6943.Foo Foo6942.foo

    let tryGetFoo (foo: Foo6943) : Foo6942 option =
        match foo with
        | Foo6943.Foo foo -> Some foo
        | Foo6943.Bar -> None
