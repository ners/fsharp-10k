namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7526 =
    | Foo of Foo7525
    | Bar

[<RequireQualifiedAccess>]
module Foo7526 =
    let foo: Foo7526 = Foo7526.Foo Foo7525.foo

    let tryGetFoo (foo: Foo7526) : Foo7525 option =
        match foo with
        | Foo7526.Foo foo -> Some foo
        | Foo7526.Bar -> None
