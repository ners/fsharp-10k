namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7553 =
    | Foo of Foo7552
    | Bar

[<RequireQualifiedAccess>]
module Foo7553 =
    let foo: Foo7553 = Foo7553.Foo Foo7552.foo

    let tryGetFoo (foo: Foo7553) : Foo7552 option =
        match foo with
        | Foo7553.Foo foo -> Some foo
        | Foo7553.Bar -> None
