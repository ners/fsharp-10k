namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7301 =
    | Foo of Foo7300
    | Bar

[<RequireQualifiedAccess>]
module Foo7301 =
    let foo: Foo7301 = Foo7301.Foo Foo7300.foo

    let tryGetFoo (foo: Foo7301) : Foo7300 option =
        match foo with
        | Foo7301.Foo foo -> Some foo
        | Foo7301.Bar -> None
