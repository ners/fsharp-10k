namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7286 =
    | Foo of Foo7285
    | Bar

[<RequireQualifiedAccess>]
module Foo7286 =
    let foo: Foo7286 = Foo7286.Foo Foo7285.foo

    let tryGetFoo (foo: Foo7286) : Foo7285 option =
        match foo with
        | Foo7286.Foo foo -> Some foo
        | Foo7286.Bar -> None
