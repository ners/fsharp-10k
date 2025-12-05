namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7153 =
    | Foo of Foo7152
    | Bar

[<RequireQualifiedAccess>]
module Foo7153 =
    let foo: Foo7153 = Foo7153.Foo Foo7152.foo

    let tryGetFoo (foo: Foo7153) : Foo7152 option =
        match foo with
        | Foo7153.Foo foo -> Some foo
        | Foo7153.Bar -> None
