namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7102 =
    | Foo of Foo7101
    | Bar

[<RequireQualifiedAccess>]
module Foo7102 =
    let foo: Foo7102 = Foo7102.Foo Foo7101.foo

    let tryGetFoo (foo: Foo7102) : Foo7101 option =
        match foo with
        | Foo7102.Foo foo -> Some foo
        | Foo7102.Bar -> None
