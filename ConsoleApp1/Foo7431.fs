namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7431 =
    | Foo of Foo7430
    | Bar

[<RequireQualifiedAccess>]
module Foo7431 =
    let foo: Foo7431 = Foo7431.Foo Foo7430.foo

    let tryGetFoo (foo: Foo7431) : Foo7430 option =
        match foo with
        | Foo7431.Foo foo -> Some foo
        | Foo7431.Bar -> None
