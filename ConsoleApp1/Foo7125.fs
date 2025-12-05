namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7125 =
    | Foo of Foo7124
    | Bar

[<RequireQualifiedAccess>]
module Foo7125 =
    let foo: Foo7125 = Foo7125.Foo Foo7124.foo

    let tryGetFoo (foo: Foo7125) : Foo7124 option =
        match foo with
        | Foo7125.Foo foo -> Some foo
        | Foo7125.Bar -> None
