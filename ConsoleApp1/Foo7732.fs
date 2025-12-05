namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7732 =
    | Foo of Foo7731
    | Bar

[<RequireQualifiedAccess>]
module Foo7732 =
    let foo: Foo7732 = Foo7732.Foo Foo7731.foo

    let tryGetFoo (foo: Foo7732) : Foo7731 option =
        match foo with
        | Foo7732.Foo foo -> Some foo
        | Foo7732.Bar -> None
