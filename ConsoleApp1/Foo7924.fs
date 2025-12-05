namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7924 =
    | Foo of Foo7923
    | Bar

[<RequireQualifiedAccess>]
module Foo7924 =
    let foo: Foo7924 = Foo7924.Foo Foo7923.foo

    let tryGetFoo (foo: Foo7924) : Foo7923 option =
        match foo with
        | Foo7924.Foo foo -> Some foo
        | Foo7924.Bar -> None
