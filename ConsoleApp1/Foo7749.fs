namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7749 =
    | Foo of Foo7748
    | Bar

[<RequireQualifiedAccess>]
module Foo7749 =
    let foo: Foo7749 = Foo7749.Foo Foo7748.foo

    let tryGetFoo (foo: Foo7749) : Foo7748 option =
        match foo with
        | Foo7749.Foo foo -> Some foo
        | Foo7749.Bar -> None
