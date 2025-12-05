namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7752 =
    | Foo of Foo7751
    | Bar

[<RequireQualifiedAccess>]
module Foo7752 =
    let foo: Foo7752 = Foo7752.Foo Foo7751.foo

    let tryGetFoo (foo: Foo7752) : Foo7751 option =
        match foo with
        | Foo7752.Foo foo -> Some foo
        | Foo7752.Bar -> None
