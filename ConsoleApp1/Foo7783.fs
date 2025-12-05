namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7783 =
    | Foo of Foo7782
    | Bar

[<RequireQualifiedAccess>]
module Foo7783 =
    let foo: Foo7783 = Foo7783.Foo Foo7782.foo

    let tryGetFoo (foo: Foo7783) : Foo7782 option =
        match foo with
        | Foo7783.Foo foo -> Some foo
        | Foo7783.Bar -> None
