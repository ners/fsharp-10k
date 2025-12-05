namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7323 =
    | Foo of Foo7322
    | Bar

[<RequireQualifiedAccess>]
module Foo7323 =
    let foo: Foo7323 = Foo7323.Foo Foo7322.foo

    let tryGetFoo (foo: Foo7323) : Foo7322 option =
        match foo with
        | Foo7323.Foo foo -> Some foo
        | Foo7323.Bar -> None
