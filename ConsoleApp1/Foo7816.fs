namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7816 =
    | Foo of Foo7815
    | Bar

[<RequireQualifiedAccess>]
module Foo7816 =
    let foo: Foo7816 = Foo7816.Foo Foo7815.foo

    let tryGetFoo (foo: Foo7816) : Foo7815 option =
        match foo with
        | Foo7816.Foo foo -> Some foo
        | Foo7816.Bar -> None
