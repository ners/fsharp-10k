namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7547 =
    | Foo of Foo7546
    | Bar

[<RequireQualifiedAccess>]
module Foo7547 =
    let foo: Foo7547 = Foo7547.Foo Foo7546.foo

    let tryGetFoo (foo: Foo7547) : Foo7546 option =
        match foo with
        | Foo7547.Foo foo -> Some foo
        | Foo7547.Bar -> None
