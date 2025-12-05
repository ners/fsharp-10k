namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7828 =
    | Foo of Foo7827
    | Bar

[<RequireQualifiedAccess>]
module Foo7828 =
    let foo: Foo7828 = Foo7828.Foo Foo7827.foo

    let tryGetFoo (foo: Foo7828) : Foo7827 option =
        match foo with
        | Foo7828.Foo foo -> Some foo
        | Foo7828.Bar -> None
