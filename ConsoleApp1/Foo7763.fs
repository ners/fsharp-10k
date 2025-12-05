namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7763 =
    | Foo of Foo7762
    | Bar

[<RequireQualifiedAccess>]
module Foo7763 =
    let foo: Foo7763 = Foo7763.Foo Foo7762.foo

    let tryGetFoo (foo: Foo7763) : Foo7762 option =
        match foo with
        | Foo7763.Foo foo -> Some foo
        | Foo7763.Bar -> None
