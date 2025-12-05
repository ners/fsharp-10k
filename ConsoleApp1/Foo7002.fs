namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7002 =
    | Foo of Foo7001
    | Bar

[<RequireQualifiedAccess>]
module Foo7002 =
    let foo: Foo7002 = Foo7002.Foo Foo7001.foo

    let tryGetFoo (foo: Foo7002) : Foo7001 option =
        match foo with
        | Foo7002.Foo foo -> Some foo
        | Foo7002.Bar -> None
