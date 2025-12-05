namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7761 =
    | Foo of Foo7760
    | Bar

[<RequireQualifiedAccess>]
module Foo7761 =
    let foo: Foo7761 = Foo7761.Foo Foo7760.foo

    let tryGetFoo (foo: Foo7761) : Foo7760 option =
        match foo with
        | Foo7761.Foo foo -> Some foo
        | Foo7761.Bar -> None
