namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7085 =
    | Foo of Foo7084
    | Bar

[<RequireQualifiedAccess>]
module Foo7085 =
    let foo: Foo7085 = Foo7085.Foo Foo7084.foo

    let tryGetFoo (foo: Foo7085) : Foo7084 option =
        match foo with
        | Foo7085.Foo foo -> Some foo
        | Foo7085.Bar -> None
