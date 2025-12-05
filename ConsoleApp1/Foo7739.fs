namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7739 =
    | Foo of Foo7738
    | Bar

[<RequireQualifiedAccess>]
module Foo7739 =
    let foo: Foo7739 = Foo7739.Foo Foo7738.foo

    let tryGetFoo (foo: Foo7739) : Foo7738 option =
        match foo with
        | Foo7739.Foo foo -> Some foo
        | Foo7739.Bar -> None
