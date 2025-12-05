namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7994 =
    | Foo of Foo7993
    | Bar

[<RequireQualifiedAccess>]
module Foo7994 =
    let foo: Foo7994 = Foo7994.Foo Foo7993.foo

    let tryGetFoo (foo: Foo7994) : Foo7993 option =
        match foo with
        | Foo7994.Foo foo -> Some foo
        | Foo7994.Bar -> None
