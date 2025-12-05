namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7747 =
    | Foo of Foo7746
    | Bar

[<RequireQualifiedAccess>]
module Foo7747 =
    let foo: Foo7747 = Foo7747.Foo Foo7746.foo

    let tryGetFoo (foo: Foo7747) : Foo7746 option =
        match foo with
        | Foo7747.Foo foo -> Some foo
        | Foo7747.Bar -> None
