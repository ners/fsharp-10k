namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7943 =
    | Foo of Foo7942
    | Bar

[<RequireQualifiedAccess>]
module Foo7943 =
    let foo: Foo7943 = Foo7943.Foo Foo7942.foo

    let tryGetFoo (foo: Foo7943) : Foo7942 option =
        match foo with
        | Foo7943.Foo foo -> Some foo
        | Foo7943.Bar -> None
