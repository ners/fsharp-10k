namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7615 =
    | Foo of Foo7614
    | Bar

[<RequireQualifiedAccess>]
module Foo7615 =
    let foo: Foo7615 = Foo7615.Foo Foo7614.foo

    let tryGetFoo (foo: Foo7615) : Foo7614 option =
        match foo with
        | Foo7615.Foo foo -> Some foo
        | Foo7615.Bar -> None
