namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7589 =
    | Foo of Foo7588
    | Bar

[<RequireQualifiedAccess>]
module Foo7589 =
    let foo: Foo7589 = Foo7589.Foo Foo7588.foo

    let tryGetFoo (foo: Foo7589) : Foo7588 option =
        match foo with
        | Foo7589.Foo foo -> Some foo
        | Foo7589.Bar -> None
