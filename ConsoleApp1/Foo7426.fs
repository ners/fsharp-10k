namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7426 =
    | Foo of Foo7425
    | Bar

[<RequireQualifiedAccess>]
module Foo7426 =
    let foo: Foo7426 = Foo7426.Foo Foo7425.foo

    let tryGetFoo (foo: Foo7426) : Foo7425 option =
        match foo with
        | Foo7426.Foo foo -> Some foo
        | Foo7426.Bar -> None
