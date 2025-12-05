namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7382 =
    | Foo of Foo7381
    | Bar

[<RequireQualifiedAccess>]
module Foo7382 =
    let foo: Foo7382 = Foo7382.Foo Foo7381.foo

    let tryGetFoo (foo: Foo7382) : Foo7381 option =
        match foo with
        | Foo7382.Foo foo -> Some foo
        | Foo7382.Bar -> None
