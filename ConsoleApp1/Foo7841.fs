namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7841 =
    | Foo of Foo7840
    | Bar

[<RequireQualifiedAccess>]
module Foo7841 =
    let foo: Foo7841 = Foo7841.Foo Foo7840.foo

    let tryGetFoo (foo: Foo7841) : Foo7840 option =
        match foo with
        | Foo7841.Foo foo -> Some foo
        | Foo7841.Bar -> None
