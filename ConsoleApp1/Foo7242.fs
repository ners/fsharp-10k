namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7242 =
    | Foo of Foo7241
    | Bar

[<RequireQualifiedAccess>]
module Foo7242 =
    let foo: Foo7242 = Foo7242.Foo Foo7241.foo

    let tryGetFoo (foo: Foo7242) : Foo7241 option =
        match foo with
        | Foo7242.Foo foo -> Some foo
        | Foo7242.Bar -> None
