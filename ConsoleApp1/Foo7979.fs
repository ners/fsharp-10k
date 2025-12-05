namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7979 =
    | Foo of Foo7978
    | Bar

[<RequireQualifiedAccess>]
module Foo7979 =
    let foo: Foo7979 = Foo7979.Foo Foo7978.foo

    let tryGetFoo (foo: Foo7979) : Foo7978 option =
        match foo with
        | Foo7979.Foo foo -> Some foo
        | Foo7979.Bar -> None
