namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7045 =
    | Foo of Foo7044
    | Bar

[<RequireQualifiedAccess>]
module Foo7045 =
    let foo: Foo7045 = Foo7045.Foo Foo7044.foo

    let tryGetFoo (foo: Foo7045) : Foo7044 option =
        match foo with
        | Foo7045.Foo foo -> Some foo
        | Foo7045.Bar -> None
