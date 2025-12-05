namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7966 =
    | Foo of Foo7965
    | Bar

[<RequireQualifiedAccess>]
module Foo7966 =
    let foo: Foo7966 = Foo7966.Foo Foo7965.foo

    let tryGetFoo (foo: Foo7966) : Foo7965 option =
        match foo with
        | Foo7966.Foo foo -> Some foo
        | Foo7966.Bar -> None
