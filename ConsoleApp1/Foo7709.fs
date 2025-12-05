namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7709 =
    | Foo of Foo7708
    | Bar

[<RequireQualifiedAccess>]
module Foo7709 =
    let foo: Foo7709 = Foo7709.Foo Foo7708.foo

    let tryGetFoo (foo: Foo7709) : Foo7708 option =
        match foo with
        | Foo7709.Foo foo -> Some foo
        | Foo7709.Bar -> None
