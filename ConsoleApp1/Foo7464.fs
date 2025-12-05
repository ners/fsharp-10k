namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7464 =
    | Foo of Foo7463
    | Bar

[<RequireQualifiedAccess>]
module Foo7464 =
    let foo: Foo7464 = Foo7464.Foo Foo7463.foo

    let tryGetFoo (foo: Foo7464) : Foo7463 option =
        match foo with
        | Foo7464.Foo foo -> Some foo
        | Foo7464.Bar -> None
