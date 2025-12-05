namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7086 =
    | Foo of Foo7085
    | Bar

[<RequireQualifiedAccess>]
module Foo7086 =
    let foo: Foo7086 = Foo7086.Foo Foo7085.foo

    let tryGetFoo (foo: Foo7086) : Foo7085 option =
        match foo with
        | Foo7086.Foo foo -> Some foo
        | Foo7086.Bar -> None
