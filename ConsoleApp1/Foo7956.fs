namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7956 =
    | Foo of Foo7955
    | Bar

[<RequireQualifiedAccess>]
module Foo7956 =
    let foo: Foo7956 = Foo7956.Foo Foo7955.foo

    let tryGetFoo (foo: Foo7956) : Foo7955 option =
        match foo with
        | Foo7956.Foo foo -> Some foo
        | Foo7956.Bar -> None
