namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7329 =
    | Foo of Foo7328
    | Bar

[<RequireQualifiedAccess>]
module Foo7329 =
    let foo: Foo7329 = Foo7329.Foo Foo7328.foo

    let tryGetFoo (foo: Foo7329) : Foo7328 option =
        match foo with
        | Foo7329.Foo foo -> Some foo
        | Foo7329.Bar -> None
