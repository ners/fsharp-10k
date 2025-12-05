namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7317 =
    | Foo of Foo7316
    | Bar

[<RequireQualifiedAccess>]
module Foo7317 =
    let foo: Foo7317 = Foo7317.Foo Foo7316.foo

    let tryGetFoo (foo: Foo7317) : Foo7316 option =
        match foo with
        | Foo7317.Foo foo -> Some foo
        | Foo7317.Bar -> None
