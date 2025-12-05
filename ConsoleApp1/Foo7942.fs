namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7942 =
    | Foo of Foo7941
    | Bar

[<RequireQualifiedAccess>]
module Foo7942 =
    let foo: Foo7942 = Foo7942.Foo Foo7941.foo

    let tryGetFoo (foo: Foo7942) : Foo7941 option =
        match foo with
        | Foo7942.Foo foo -> Some foo
        | Foo7942.Bar -> None
