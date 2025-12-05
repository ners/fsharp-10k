namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7895 =
    | Foo of Foo7894
    | Bar

[<RequireQualifiedAccess>]
module Foo7895 =
    let foo: Foo7895 = Foo7895.Foo Foo7894.foo

    let tryGetFoo (foo: Foo7895) : Foo7894 option =
        match foo with
        | Foo7895.Foo foo -> Some foo
        | Foo7895.Bar -> None
