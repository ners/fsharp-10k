namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2395 =
    | Foo of Foo2394
    | Bar

[<RequireQualifiedAccess>]
module Foo2395 =
    let foo: Foo2395 = Foo2395.Foo Foo2394.foo

    let tryGetFoo (foo: Foo2395) : Foo2394 option =
        match foo with
        | Foo2395.Foo foo -> Some foo
        | Foo2395.Bar -> None
