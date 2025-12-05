namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7157 =
    | Foo of Foo7156
    | Bar

[<RequireQualifiedAccess>]
module Foo7157 =
    let foo: Foo7157 = Foo7157.Foo Foo7156.foo

    let tryGetFoo (foo: Foo7157) : Foo7156 option =
        match foo with
        | Foo7157.Foo foo -> Some foo
        | Foo7157.Bar -> None
