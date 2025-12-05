namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7279 =
    | Foo of Foo7278
    | Bar

[<RequireQualifiedAccess>]
module Foo7279 =
    let foo: Foo7279 = Foo7279.Foo Foo7278.foo

    let tryGetFoo (foo: Foo7279) : Foo7278 option =
        match foo with
        | Foo7279.Foo foo -> Some foo
        | Foo7279.Bar -> None
