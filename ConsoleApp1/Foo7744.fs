namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7744 =
    | Foo of Foo7743
    | Bar

[<RequireQualifiedAccess>]
module Foo7744 =
    let foo: Foo7744 = Foo7744.Foo Foo7743.foo

    let tryGetFoo (foo: Foo7744) : Foo7743 option =
        match foo with
        | Foo7744.Foo foo -> Some foo
        | Foo7744.Bar -> None
