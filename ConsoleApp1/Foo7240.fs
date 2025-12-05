namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7240 =
    | Foo of Foo7239
    | Bar

[<RequireQualifiedAccess>]
module Foo7240 =
    let foo: Foo7240 = Foo7240.Foo Foo7239.foo

    let tryGetFoo (foo: Foo7240) : Foo7239 option =
        match foo with
        | Foo7240.Foo foo -> Some foo
        | Foo7240.Bar -> None
