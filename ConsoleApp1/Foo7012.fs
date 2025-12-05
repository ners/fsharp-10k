namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7012 =
    | Foo of Foo7011
    | Bar

[<RequireQualifiedAccess>]
module Foo7012 =
    let foo: Foo7012 = Foo7012.Foo Foo7011.foo

    let tryGetFoo (foo: Foo7012) : Foo7011 option =
        match foo with
        | Foo7012.Foo foo -> Some foo
        | Foo7012.Bar -> None
