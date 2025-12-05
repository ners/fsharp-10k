namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7353 =
    | Foo of Foo7352
    | Bar

[<RequireQualifiedAccess>]
module Foo7353 =
    let foo: Foo7353 = Foo7353.Foo Foo7352.foo

    let tryGetFoo (foo: Foo7353) : Foo7352 option =
        match foo with
        | Foo7353.Foo foo -> Some foo
        | Foo7353.Bar -> None
