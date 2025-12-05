namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7236 =
    | Foo of Foo7235
    | Bar

[<RequireQualifiedAccess>]
module Foo7236 =
    let foo: Foo7236 = Foo7236.Foo Foo7235.foo

    let tryGetFoo (foo: Foo7236) : Foo7235 option =
        match foo with
        | Foo7236.Foo foo -> Some foo
        | Foo7236.Bar -> None
