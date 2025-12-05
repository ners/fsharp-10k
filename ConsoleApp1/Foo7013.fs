namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7013 =
    | Foo of Foo7012
    | Bar

[<RequireQualifiedAccess>]
module Foo7013 =
    let foo: Foo7013 = Foo7013.Foo Foo7012.foo

    let tryGetFoo (foo: Foo7013) : Foo7012 option =
        match foo with
        | Foo7013.Foo foo -> Some foo
        | Foo7013.Bar -> None
