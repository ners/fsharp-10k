namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7430 =
    | Foo of Foo7429
    | Bar

[<RequireQualifiedAccess>]
module Foo7430 =
    let foo: Foo7430 = Foo7430.Foo Foo7429.foo

    let tryGetFoo (foo: Foo7430) : Foo7429 option =
        match foo with
        | Foo7430.Foo foo -> Some foo
        | Foo7430.Bar -> None
