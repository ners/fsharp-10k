namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7849 =
    | Foo of Foo7848
    | Bar

[<RequireQualifiedAccess>]
module Foo7849 =
    let foo: Foo7849 = Foo7849.Foo Foo7848.foo

    let tryGetFoo (foo: Foo7849) : Foo7848 option =
        match foo with
        | Foo7849.Foo foo -> Some foo
        | Foo7849.Bar -> None
