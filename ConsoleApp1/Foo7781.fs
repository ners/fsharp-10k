namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7781 =
    | Foo of Foo7780
    | Bar

[<RequireQualifiedAccess>]
module Foo7781 =
    let foo: Foo7781 = Foo7781.Foo Foo7780.foo

    let tryGetFoo (foo: Foo7781) : Foo7780 option =
        match foo with
        | Foo7781.Foo foo -> Some foo
        | Foo7781.Bar -> None
