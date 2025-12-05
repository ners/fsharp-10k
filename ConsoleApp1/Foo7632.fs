namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7632 =
    | Foo of Foo7631
    | Bar

[<RequireQualifiedAccess>]
module Foo7632 =
    let foo: Foo7632 = Foo7632.Foo Foo7631.foo

    let tryGetFoo (foo: Foo7632) : Foo7631 option =
        match foo with
        | Foo7632.Foo foo -> Some foo
        | Foo7632.Bar -> None
