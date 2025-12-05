namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7379 =
    | Foo of Foo7378
    | Bar

[<RequireQualifiedAccess>]
module Foo7379 =
    let foo: Foo7379 = Foo7379.Foo Foo7378.foo

    let tryGetFoo (foo: Foo7379) : Foo7378 option =
        match foo with
        | Foo7379.Foo foo -> Some foo
        | Foo7379.Bar -> None
