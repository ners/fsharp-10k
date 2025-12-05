namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7693 =
    | Foo of Foo7692
    | Bar

[<RequireQualifiedAccess>]
module Foo7693 =
    let foo: Foo7693 = Foo7693.Foo Foo7692.foo

    let tryGetFoo (foo: Foo7693) : Foo7692 option =
        match foo with
        | Foo7693.Foo foo -> Some foo
        | Foo7693.Bar -> None
