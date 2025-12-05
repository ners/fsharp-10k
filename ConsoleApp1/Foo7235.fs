namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7235 =
    | Foo of Foo7234
    | Bar

[<RequireQualifiedAccess>]
module Foo7235 =
    let foo: Foo7235 = Foo7235.Foo Foo7234.foo

    let tryGetFoo (foo: Foo7235) : Foo7234 option =
        match foo with
        | Foo7235.Foo foo -> Some foo
        | Foo7235.Bar -> None
