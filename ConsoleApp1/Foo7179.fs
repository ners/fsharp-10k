namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7179 =
    | Foo of Foo7178
    | Bar

[<RequireQualifiedAccess>]
module Foo7179 =
    let foo: Foo7179 = Foo7179.Foo Foo7178.foo

    let tryGetFoo (foo: Foo7179) : Foo7178 option =
        match foo with
        | Foo7179.Foo foo -> Some foo
        | Foo7179.Bar -> None
