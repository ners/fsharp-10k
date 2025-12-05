namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7403 =
    | Foo of Foo7402
    | Bar

[<RequireQualifiedAccess>]
module Foo7403 =
    let foo: Foo7403 = Foo7403.Foo Foo7402.foo

    let tryGetFoo (foo: Foo7403) : Foo7402 option =
        match foo with
        | Foo7403.Foo foo -> Some foo
        | Foo7403.Bar -> None
