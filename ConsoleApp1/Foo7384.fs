namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7384 =
    | Foo of Foo7383
    | Bar

[<RequireQualifiedAccess>]
module Foo7384 =
    let foo: Foo7384 = Foo7384.Foo Foo7383.foo

    let tryGetFoo (foo: Foo7384) : Foo7383 option =
        match foo with
        | Foo7384.Foo foo -> Some foo
        | Foo7384.Bar -> None
