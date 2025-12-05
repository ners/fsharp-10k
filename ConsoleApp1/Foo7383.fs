namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7383 =
    | Foo of Foo7382
    | Bar

[<RequireQualifiedAccess>]
module Foo7383 =
    let foo: Foo7383 = Foo7383.Foo Foo7382.foo

    let tryGetFoo (foo: Foo7383) : Foo7382 option =
        match foo with
        | Foo7383.Foo foo -> Some foo
        | Foo7383.Bar -> None
