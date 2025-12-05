namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7654 =
    | Foo of Foo7653
    | Bar

[<RequireQualifiedAccess>]
module Foo7654 =
    let foo: Foo7654 = Foo7654.Foo Foo7653.foo

    let tryGetFoo (foo: Foo7654) : Foo7653 option =
        match foo with
        | Foo7654.Foo foo -> Some foo
        | Foo7654.Bar -> None
