namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7292 =
    | Foo of Foo7291
    | Bar

[<RequireQualifiedAccess>]
module Foo7292 =
    let foo: Foo7292 = Foo7292.Foo Foo7291.foo

    let tryGetFoo (foo: Foo7292) : Foo7291 option =
        match foo with
        | Foo7292.Foo foo -> Some foo
        | Foo7292.Bar -> None
