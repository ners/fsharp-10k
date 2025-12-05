namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7065 =
    | Foo of Foo7064
    | Bar

[<RequireQualifiedAccess>]
module Foo7065 =
    let foo: Foo7065 = Foo7065.Foo Foo7064.foo

    let tryGetFoo (foo: Foo7065) : Foo7064 option =
        match foo with
        | Foo7065.Foo foo -> Some foo
        | Foo7065.Bar -> None
