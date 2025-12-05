namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7174 =
    | Foo of Foo7173
    | Bar

[<RequireQualifiedAccess>]
module Foo7174 =
    let foo: Foo7174 = Foo7174.Foo Foo7173.foo

    let tryGetFoo (foo: Foo7174) : Foo7173 option =
        match foo with
        | Foo7174.Foo foo -> Some foo
        | Foo7174.Bar -> None
