namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7004 =
    | Foo of Foo7003
    | Bar

[<RequireQualifiedAccess>]
module Foo7004 =
    let foo: Foo7004 = Foo7004.Foo Foo7003.foo

    let tryGetFoo (foo: Foo7004) : Foo7003 option =
        match foo with
        | Foo7004.Foo foo -> Some foo
        | Foo7004.Bar -> None
