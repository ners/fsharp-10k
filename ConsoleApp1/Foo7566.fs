namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7566 =
    | Foo of Foo7565
    | Bar

[<RequireQualifiedAccess>]
module Foo7566 =
    let foo: Foo7566 = Foo7566.Foo Foo7565.foo

    let tryGetFoo (foo: Foo7566) : Foo7565 option =
        match foo with
        | Foo7566.Foo foo -> Some foo
        | Foo7566.Bar -> None
