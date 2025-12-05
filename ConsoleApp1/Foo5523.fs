namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5523 =
    | Foo of Foo5522
    | Bar

[<RequireQualifiedAccess>]
module Foo5523 =
    let foo: Foo5523 = Foo5523.Foo Foo5522.foo

    let tryGetFoo (foo: Foo5523) : Foo5522 option =
        match foo with
        | Foo5523.Foo foo -> Some foo
        | Foo5523.Bar -> None
