namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7595 =
    | Foo of Foo7594
    | Bar

[<RequireQualifiedAccess>]
module Foo7595 =
    let foo: Foo7595 = Foo7595.Foo Foo7594.foo

    let tryGetFoo (foo: Foo7595) : Foo7594 option =
        match foo with
        | Foo7595.Foo foo -> Some foo
        | Foo7595.Bar -> None
