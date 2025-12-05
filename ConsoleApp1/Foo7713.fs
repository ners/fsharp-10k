namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7713 =
    | Foo of Foo7712
    | Bar

[<RequireQualifiedAccess>]
module Foo7713 =
    let foo: Foo7713 = Foo7713.Foo Foo7712.foo

    let tryGetFoo (foo: Foo7713) : Foo7712 option =
        match foo with
        | Foo7713.Foo foo -> Some foo
        | Foo7713.Bar -> None
