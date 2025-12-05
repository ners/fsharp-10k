namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7031 =
    | Foo of Foo7030
    | Bar

[<RequireQualifiedAccess>]
module Foo7031 =
    let foo: Foo7031 = Foo7031.Foo Foo7030.foo

    let tryGetFoo (foo: Foo7031) : Foo7030 option =
        match foo with
        | Foo7031.Foo foo -> Some foo
        | Foo7031.Bar -> None
