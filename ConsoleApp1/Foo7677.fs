namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7677 =
    | Foo of Foo7676
    | Bar

[<RequireQualifiedAccess>]
module Foo7677 =
    let foo: Foo7677 = Foo7677.Foo Foo7676.foo

    let tryGetFoo (foo: Foo7677) : Foo7676 option =
        match foo with
        | Foo7677.Foo foo -> Some foo
        | Foo7677.Bar -> None
