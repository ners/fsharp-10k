namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7776 =
    | Foo of Foo7775
    | Bar

[<RequireQualifiedAccess>]
module Foo7776 =
    let foo: Foo7776 = Foo7776.Foo Foo7775.foo

    let tryGetFoo (foo: Foo7776) : Foo7775 option =
        match foo with
        | Foo7776.Foo foo -> Some foo
        | Foo7776.Bar -> None
