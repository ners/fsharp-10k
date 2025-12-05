namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7268 =
    | Foo of Foo7267
    | Bar

[<RequireQualifiedAccess>]
module Foo7268 =
    let foo: Foo7268 = Foo7268.Foo Foo7267.foo

    let tryGetFoo (foo: Foo7268) : Foo7267 option =
        match foo with
        | Foo7268.Foo foo -> Some foo
        | Foo7268.Bar -> None
