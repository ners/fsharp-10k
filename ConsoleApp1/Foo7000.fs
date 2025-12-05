namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7000 =
    | Foo of Foo6999
    | Bar

[<RequireQualifiedAccess>]
module Foo7000 =
    let foo: Foo7000 = Foo7000.Foo Foo6999.foo

    let tryGetFoo (foo: Foo7000) : Foo6999 option =
        match foo with
        | Foo7000.Foo foo -> Some foo
        | Foo7000.Bar -> None
