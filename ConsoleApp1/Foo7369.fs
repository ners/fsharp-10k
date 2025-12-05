namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7369 =
    | Foo of Foo7368
    | Bar

[<RequireQualifiedAccess>]
module Foo7369 =
    let foo: Foo7369 = Foo7369.Foo Foo7368.foo

    let tryGetFoo (foo: Foo7369) : Foo7368 option =
        match foo with
        | Foo7369.Foo foo -> Some foo
        | Foo7369.Bar -> None
