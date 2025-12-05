namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7417 =
    | Foo of Foo7416
    | Bar

[<RequireQualifiedAccess>]
module Foo7417 =
    let foo: Foo7417 = Foo7417.Foo Foo7416.foo

    let tryGetFoo (foo: Foo7417) : Foo7416 option =
        match foo with
        | Foo7417.Foo foo -> Some foo
        | Foo7417.Bar -> None
