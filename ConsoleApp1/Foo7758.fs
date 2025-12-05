namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7758 =
    | Foo of Foo7757
    | Bar

[<RequireQualifiedAccess>]
module Foo7758 =
    let foo: Foo7758 = Foo7758.Foo Foo7757.foo

    let tryGetFoo (foo: Foo7758) : Foo7757 option =
        match foo with
        | Foo7758.Foo foo -> Some foo
        | Foo7758.Bar -> None
