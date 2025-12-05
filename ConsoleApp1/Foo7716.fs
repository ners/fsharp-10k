namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7716 =
    | Foo of Foo7715
    | Bar

[<RequireQualifiedAccess>]
module Foo7716 =
    let foo: Foo7716 = Foo7716.Foo Foo7715.foo

    let tryGetFoo (foo: Foo7716) : Foo7715 option =
        match foo with
        | Foo7716.Foo foo -> Some foo
        | Foo7716.Bar -> None
