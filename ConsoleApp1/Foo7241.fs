namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7241 =
    | Foo of Foo7240
    | Bar

[<RequireQualifiedAccess>]
module Foo7241 =
    let foo: Foo7241 = Foo7241.Foo Foo7240.foo

    let tryGetFoo (foo: Foo7241) : Foo7240 option =
        match foo with
        | Foo7241.Foo foo -> Some foo
        | Foo7241.Bar -> None
