namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7001 =
    | Foo of Foo7000
    | Bar

[<RequireQualifiedAccess>]
module Foo7001 =
    let foo: Foo7001 = Foo7001.Foo Foo7000.foo

    let tryGetFoo (foo: Foo7001) : Foo7000 option =
        match foo with
        | Foo7001.Foo foo -> Some foo
        | Foo7001.Bar -> None
