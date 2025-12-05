namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7302 =
    | Foo of Foo7301
    | Bar

[<RequireQualifiedAccess>]
module Foo7302 =
    let foo: Foo7302 = Foo7302.Foo Foo7301.foo

    let tryGetFoo (foo: Foo7302) : Foo7301 option =
        match foo with
        | Foo7302.Foo foo -> Some foo
        | Foo7302.Bar -> None
