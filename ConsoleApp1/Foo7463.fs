namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7463 =
    | Foo of Foo7462
    | Bar

[<RequireQualifiedAccess>]
module Foo7463 =
    let foo: Foo7463 = Foo7463.Foo Foo7462.foo

    let tryGetFoo (foo: Foo7463) : Foo7462 option =
        match foo with
        | Foo7463.Foo foo -> Some foo
        | Foo7463.Bar -> None
