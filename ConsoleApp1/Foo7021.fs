namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7021 =
    | Foo of Foo7020
    | Bar

[<RequireQualifiedAccess>]
module Foo7021 =
    let foo: Foo7021 = Foo7021.Foo Foo7020.foo

    let tryGetFoo (foo: Foo7021) : Foo7020 option =
        match foo with
        | Foo7021.Foo foo -> Some foo
        | Foo7021.Bar -> None
