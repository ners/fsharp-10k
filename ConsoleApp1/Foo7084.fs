namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7084 =
    | Foo of Foo7083
    | Bar

[<RequireQualifiedAccess>]
module Foo7084 =
    let foo: Foo7084 = Foo7084.Foo Foo7083.foo

    let tryGetFoo (foo: Foo7084) : Foo7083 option =
        match foo with
        | Foo7084.Foo foo -> Some foo
        | Foo7084.Bar -> None
