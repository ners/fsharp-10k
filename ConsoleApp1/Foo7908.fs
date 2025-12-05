namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7908 =
    | Foo of Foo7907
    | Bar

[<RequireQualifiedAccess>]
module Foo7908 =
    let foo: Foo7908 = Foo7908.Foo Foo7907.foo

    let tryGetFoo (foo: Foo7908) : Foo7907 option =
        match foo with
        | Foo7908.Foo foo -> Some foo
        | Foo7908.Bar -> None
