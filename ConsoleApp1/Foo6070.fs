namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6070 =
    | Foo of Foo6069
    | Bar

[<RequireQualifiedAccess>]
module Foo6070 =
    let foo: Foo6070 = Foo6070.Foo Foo6069.foo

    let tryGetFoo (foo: Foo6070) : Foo6069 option =
        match foo with
        | Foo6070.Foo foo -> Some foo
        | Foo6070.Bar -> None
