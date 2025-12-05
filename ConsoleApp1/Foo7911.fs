namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7911 =
    | Foo of Foo7910
    | Bar

[<RequireQualifiedAccess>]
module Foo7911 =
    let foo: Foo7911 = Foo7911.Foo Foo7910.foo

    let tryGetFoo (foo: Foo7911) : Foo7910 option =
        match foo with
        | Foo7911.Foo foo -> Some foo
        | Foo7911.Bar -> None
