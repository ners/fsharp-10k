namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7906 =
    | Foo of Foo7905
    | Bar

[<RequireQualifiedAccess>]
module Foo7906 =
    let foo: Foo7906 = Foo7906.Foo Foo7905.foo

    let tryGetFoo (foo: Foo7906) : Foo7905 option =
        match foo with
        | Foo7906.Foo foo -> Some foo
        | Foo7906.Bar -> None
