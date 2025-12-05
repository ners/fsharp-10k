namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7095 =
    | Foo of Foo7094
    | Bar

[<RequireQualifiedAccess>]
module Foo7095 =
    let foo: Foo7095 = Foo7095.Foo Foo7094.foo

    let tryGetFoo (foo: Foo7095) : Foo7094 option =
        match foo with
        | Foo7095.Foo foo -> Some foo
        | Foo7095.Bar -> None
