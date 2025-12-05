namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7720 =
    | Foo of Foo7719
    | Bar

[<RequireQualifiedAccess>]
module Foo7720 =
    let foo: Foo7720 = Foo7720.Foo Foo7719.foo

    let tryGetFoo (foo: Foo7720) : Foo7719 option =
        match foo with
        | Foo7720.Foo foo -> Some foo
        | Foo7720.Bar -> None
