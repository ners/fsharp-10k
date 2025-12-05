namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7008 =
    | Foo of Foo7007
    | Bar

[<RequireQualifiedAccess>]
module Foo7008 =
    let foo: Foo7008 = Foo7008.Foo Foo7007.foo

    let tryGetFoo (foo: Foo7008) : Foo7007 option =
        match foo with
        | Foo7008.Foo foo -> Some foo
        | Foo7008.Bar -> None
