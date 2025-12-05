namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7740 =
    | Foo of Foo7739
    | Bar

[<RequireQualifiedAccess>]
module Foo7740 =
    let foo: Foo7740 = Foo7740.Foo Foo7739.foo

    let tryGetFoo (foo: Foo7740) : Foo7739 option =
        match foo with
        | Foo7740.Foo foo -> Some foo
        | Foo7740.Bar -> None
