namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7791 =
    | Foo of Foo7790
    | Bar

[<RequireQualifiedAccess>]
module Foo7791 =
    let foo: Foo7791 = Foo7791.Foo Foo7790.foo

    let tryGetFoo (foo: Foo7791) : Foo7790 option =
        match foo with
        | Foo7791.Foo foo -> Some foo
        | Foo7791.Bar -> None
