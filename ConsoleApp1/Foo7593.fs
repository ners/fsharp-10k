namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7593 =
    | Foo of Foo7592
    | Bar

[<RequireQualifiedAccess>]
module Foo7593 =
    let foo: Foo7593 = Foo7593.Foo Foo7592.foo

    let tryGetFoo (foo: Foo7593) : Foo7592 option =
        match foo with
        | Foo7593.Foo foo -> Some foo
        | Foo7593.Bar -> None
