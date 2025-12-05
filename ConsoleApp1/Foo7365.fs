namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7365 =
    | Foo of Foo7364
    | Bar

[<RequireQualifiedAccess>]
module Foo7365 =
    let foo: Foo7365 = Foo7365.Foo Foo7364.foo

    let tryGetFoo (foo: Foo7365) : Foo7364 option =
        match foo with
        | Foo7365.Foo foo -> Some foo
        | Foo7365.Bar -> None
