namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5556 =
    | Foo of Foo5555
    | Bar

[<RequireQualifiedAccess>]
module Foo5556 =
    let foo: Foo5556 = Foo5556.Foo Foo5555.foo

    let tryGetFoo (foo: Foo5556) : Foo5555 option =
        match foo with
        | Foo5556.Foo foo -> Some foo
        | Foo5556.Bar -> None
