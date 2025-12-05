namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7293 =
    | Foo of Foo7292
    | Bar

[<RequireQualifiedAccess>]
module Foo7293 =
    let foo: Foo7293 = Foo7293.Foo Foo7292.foo

    let tryGetFoo (foo: Foo7293) : Foo7292 option =
        match foo with
        | Foo7293.Foo foo -> Some foo
        | Foo7293.Bar -> None
