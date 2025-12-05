namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7898 =
    | Foo of Foo7897
    | Bar

[<RequireQualifiedAccess>]
module Foo7898 =
    let foo: Foo7898 = Foo7898.Foo Foo7897.foo

    let tryGetFoo (foo: Foo7898) : Foo7897 option =
        match foo with
        | Foo7898.Foo foo -> Some foo
        | Foo7898.Bar -> None
