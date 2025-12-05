namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7011 =
    | Foo of Foo7010
    | Bar

[<RequireQualifiedAccess>]
module Foo7011 =
    let foo: Foo7011 = Foo7011.Foo Foo7010.foo

    let tryGetFoo (foo: Foo7011) : Foo7010 option =
        match foo with
        | Foo7011.Foo foo -> Some foo
        | Foo7011.Bar -> None
