namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7817 =
    | Foo of Foo7816
    | Bar

[<RequireQualifiedAccess>]
module Foo7817 =
    let foo: Foo7817 = Foo7817.Foo Foo7816.foo

    let tryGetFoo (foo: Foo7817) : Foo7816 option =
        match foo with
        | Foo7817.Foo foo -> Some foo
        | Foo7817.Bar -> None
