namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7967 =
    | Foo of Foo7966
    | Bar

[<RequireQualifiedAccess>]
module Foo7967 =
    let foo: Foo7967 = Foo7967.Foo Foo7966.foo

    let tryGetFoo (foo: Foo7967) : Foo7966 option =
        match foo with
        | Foo7967.Foo foo -> Some foo
        | Foo7967.Bar -> None
