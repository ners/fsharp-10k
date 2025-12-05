namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7840 =
    | Foo of Foo7839
    | Bar

[<RequireQualifiedAccess>]
module Foo7840 =
    let foo: Foo7840 = Foo7840.Foo Foo7839.foo

    let tryGetFoo (foo: Foo7840) : Foo7839 option =
        match foo with
        | Foo7840.Foo foo -> Some foo
        | Foo7840.Bar -> None
