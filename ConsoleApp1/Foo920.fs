namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo920 =
    | Foo of Foo919
    | Bar

[<RequireQualifiedAccess>]
module Foo920 =
    let foo: Foo920 = Foo920.Foo Foo919.foo

    let tryGetFoo (foo: Foo920) : Foo919 option =
        match foo with
        | Foo920.Foo foo -> Some foo
        | Foo920.Bar -> None
