namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7078 =
    | Foo of Foo7077
    | Bar

[<RequireQualifiedAccess>]
module Foo7078 =
    let foo: Foo7078 = Foo7078.Foo Foo7077.foo

    let tryGetFoo (foo: Foo7078) : Foo7077 option =
        match foo with
        | Foo7078.Foo foo -> Some foo
        | Foo7078.Bar -> None
