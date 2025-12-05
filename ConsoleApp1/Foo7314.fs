namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7314 =
    | Foo of Foo7313
    | Bar

[<RequireQualifiedAccess>]
module Foo7314 =
    let foo: Foo7314 = Foo7314.Foo Foo7313.foo

    let tryGetFoo (foo: Foo7314) : Foo7313 option =
        match foo with
        | Foo7314.Foo foo -> Some foo
        | Foo7314.Bar -> None
