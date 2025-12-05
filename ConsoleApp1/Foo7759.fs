namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7759 =
    | Foo of Foo7758
    | Bar

[<RequireQualifiedAccess>]
module Foo7759 =
    let foo: Foo7759 = Foo7759.Foo Foo7758.foo

    let tryGetFoo (foo: Foo7759) : Foo7758 option =
        match foo with
        | Foo7759.Foo foo -> Some foo
        | Foo7759.Bar -> None
