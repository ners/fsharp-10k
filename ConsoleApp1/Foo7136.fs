namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7136 =
    | Foo of Foo7135
    | Bar

[<RequireQualifiedAccess>]
module Foo7136 =
    let foo: Foo7136 = Foo7136.Foo Foo7135.foo

    let tryGetFoo (foo: Foo7136) : Foo7135 option =
        match foo with
        | Foo7136.Foo foo -> Some foo
        | Foo7136.Bar -> None
