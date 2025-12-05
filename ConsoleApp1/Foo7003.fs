namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7003 =
    | Foo of Foo7002
    | Bar

[<RequireQualifiedAccess>]
module Foo7003 =
    let foo: Foo7003 = Foo7003.Foo Foo7002.foo

    let tryGetFoo (foo: Foo7003) : Foo7002 option =
        match foo with
        | Foo7003.Foo foo -> Some foo
        | Foo7003.Bar -> None
