namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7218 =
    | Foo of Foo7217
    | Bar

[<RequireQualifiedAccess>]
module Foo7218 =
    let foo: Foo7218 = Foo7218.Foo Foo7217.foo

    let tryGetFoo (foo: Foo7218) : Foo7217 option =
        match foo with
        | Foo7218.Foo foo -> Some foo
        | Foo7218.Bar -> None
