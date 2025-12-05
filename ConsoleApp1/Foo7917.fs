namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7917 =
    | Foo of Foo7916
    | Bar

[<RequireQualifiedAccess>]
module Foo7917 =
    let foo: Foo7917 = Foo7917.Foo Foo7916.foo

    let tryGetFoo (foo: Foo7917) : Foo7916 option =
        match foo with
        | Foo7917.Foo foo -> Some foo
        | Foo7917.Bar -> None
