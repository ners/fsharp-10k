namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7971 =
    | Foo of Foo7970
    | Bar

[<RequireQualifiedAccess>]
module Foo7971 =
    let foo: Foo7971 = Foo7971.Foo Foo7970.foo

    let tryGetFoo (foo: Foo7971) : Foo7970 option =
        match foo with
        | Foo7971.Foo foo -> Some foo
        | Foo7971.Bar -> None
