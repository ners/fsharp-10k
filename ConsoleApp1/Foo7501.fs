namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7501 =
    | Foo of Foo7500
    | Bar

[<RequireQualifiedAccess>]
module Foo7501 =
    let foo: Foo7501 = Foo7501.Foo Foo7500.foo

    let tryGetFoo (foo: Foo7501) : Foo7500 option =
        match foo with
        | Foo7501.Foo foo -> Some foo
        | Foo7501.Bar -> None
