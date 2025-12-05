namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7175 =
    | Foo of Foo7174
    | Bar

[<RequireQualifiedAccess>]
module Foo7175 =
    let foo: Foo7175 = Foo7175.Foo Foo7174.foo

    let tryGetFoo (foo: Foo7175) : Foo7174 option =
        match foo with
        | Foo7175.Foo foo -> Some foo
        | Foo7175.Bar -> None
