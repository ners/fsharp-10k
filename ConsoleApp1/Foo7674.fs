namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7674 =
    | Foo of Foo7673
    | Bar

[<RequireQualifiedAccess>]
module Foo7674 =
    let foo: Foo7674 = Foo7674.Foo Foo7673.foo

    let tryGetFoo (foo: Foo7674) : Foo7673 option =
        match foo with
        | Foo7674.Foo foo -> Some foo
        | Foo7674.Bar -> None
