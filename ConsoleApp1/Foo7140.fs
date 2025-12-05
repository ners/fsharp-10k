namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7140 =
    | Foo of Foo7139
    | Bar

[<RequireQualifiedAccess>]
module Foo7140 =
    let foo: Foo7140 = Foo7140.Foo Foo7139.foo

    let tryGetFoo (foo: Foo7140) : Foo7139 option =
        match foo with
        | Foo7140.Foo foo -> Some foo
        | Foo7140.Bar -> None
