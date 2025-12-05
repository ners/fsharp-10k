namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7960 =
    | Foo of Foo7959
    | Bar

[<RequireQualifiedAccess>]
module Foo7960 =
    let foo: Foo7960 = Foo7960.Foo Foo7959.foo

    let tryGetFoo (foo: Foo7960) : Foo7959 option =
        match foo with
        | Foo7960.Foo foo -> Some foo
        | Foo7960.Bar -> None
