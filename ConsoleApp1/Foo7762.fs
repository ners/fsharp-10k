namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7762 =
    | Foo of Foo7761
    | Bar

[<RequireQualifiedAccess>]
module Foo7762 =
    let foo: Foo7762 = Foo7762.Foo Foo7761.foo

    let tryGetFoo (foo: Foo7762) : Foo7761 option =
        match foo with
        | Foo7762.Foo foo -> Some foo
        | Foo7762.Bar -> None
