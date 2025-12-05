namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7782 =
    | Foo of Foo7781
    | Bar

[<RequireQualifiedAccess>]
module Foo7782 =
    let foo: Foo7782 = Foo7782.Foo Foo7781.foo

    let tryGetFoo (foo: Foo7782) : Foo7781 option =
        match foo with
        | Foo7782.Foo foo -> Some foo
        | Foo7782.Bar -> None
