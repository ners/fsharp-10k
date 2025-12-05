namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7995 =
    | Foo of Foo7994
    | Bar

[<RequireQualifiedAccess>]
module Foo7995 =
    let foo: Foo7995 = Foo7995.Foo Foo7994.foo

    let tryGetFoo (foo: Foo7995) : Foo7994 option =
        match foo with
        | Foo7995.Foo foo -> Some foo
        | Foo7995.Bar -> None
