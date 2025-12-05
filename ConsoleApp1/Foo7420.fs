namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7420 =
    | Foo of Foo7419
    | Bar

[<RequireQualifiedAccess>]
module Foo7420 =
    let foo: Foo7420 = Foo7420.Foo Foo7419.foo

    let tryGetFoo (foo: Foo7420) : Foo7419 option =
        match foo with
        | Foo7420.Foo foo -> Some foo
        | Foo7420.Bar -> None
