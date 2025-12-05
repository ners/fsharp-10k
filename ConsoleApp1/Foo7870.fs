namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7870 =
    | Foo of Foo7869
    | Bar

[<RequireQualifiedAccess>]
module Foo7870 =
    let foo: Foo7870 = Foo7870.Foo Foo7869.foo

    let tryGetFoo (foo: Foo7870) : Foo7869 option =
        match foo with
        | Foo7870.Foo foo -> Some foo
        | Foo7870.Bar -> None
