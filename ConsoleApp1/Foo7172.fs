namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7172 =
    | Foo of Foo7171
    | Bar

[<RequireQualifiedAccess>]
module Foo7172 =
    let foo: Foo7172 = Foo7172.Foo Foo7171.foo

    let tryGetFoo (foo: Foo7172) : Foo7171 option =
        match foo with
        | Foo7172.Foo foo -> Some foo
        | Foo7172.Bar -> None
