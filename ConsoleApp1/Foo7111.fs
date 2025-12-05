namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7111 =
    | Foo of Foo7110
    | Bar

[<RequireQualifiedAccess>]
module Foo7111 =
    let foo: Foo7111 = Foo7111.Foo Foo7110.foo

    let tryGetFoo (foo: Foo7111) : Foo7110 option =
        match foo with
        | Foo7111.Foo foo -> Some foo
        | Foo7111.Bar -> None
