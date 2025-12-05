namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7647 =
    | Foo of Foo7646
    | Bar

[<RequireQualifiedAccess>]
module Foo7647 =
    let foo: Foo7647 = Foo7647.Foo Foo7646.foo

    let tryGetFoo (foo: Foo7647) : Foo7646 option =
        match foo with
        | Foo7647.Foo foo -> Some foo
        | Foo7647.Bar -> None
