namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7225 =
    | Foo of Foo7224
    | Bar

[<RequireQualifiedAccess>]
module Foo7225 =
    let foo: Foo7225 = Foo7225.Foo Foo7224.foo

    let tryGetFoo (foo: Foo7225) : Foo7224 option =
        match foo with
        | Foo7225.Foo foo -> Some foo
        | Foo7225.Bar -> None
