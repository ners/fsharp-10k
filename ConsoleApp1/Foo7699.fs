namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7699 =
    | Foo of Foo7698
    | Bar

[<RequireQualifiedAccess>]
module Foo7699 =
    let foo: Foo7699 = Foo7699.Foo Foo7698.foo

    let tryGetFoo (foo: Foo7699) : Foo7698 option =
        match foo with
        | Foo7699.Foo foo -> Some foo
        | Foo7699.Bar -> None
