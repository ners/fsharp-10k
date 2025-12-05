namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7243 =
    | Foo of Foo7242
    | Bar

[<RequireQualifiedAccess>]
module Foo7243 =
    let foo: Foo7243 = Foo7243.Foo Foo7242.foo

    let tryGetFoo (foo: Foo7243) : Foo7242 option =
        match foo with
        | Foo7243.Foo foo -> Some foo
        | Foo7243.Bar -> None
