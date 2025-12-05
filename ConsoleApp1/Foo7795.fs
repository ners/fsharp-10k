namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7795 =
    | Foo of Foo7794
    | Bar

[<RequireQualifiedAccess>]
module Foo7795 =
    let foo: Foo7795 = Foo7795.Foo Foo7794.foo

    let tryGetFoo (foo: Foo7795) : Foo7794 option =
        match foo with
        | Foo7795.Foo foo -> Some foo
        | Foo7795.Bar -> None
