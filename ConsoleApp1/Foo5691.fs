namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5691 =
    | Foo of Foo5690
    | Bar

[<RequireQualifiedAccess>]
module Foo5691 =
    let foo: Foo5691 = Foo5691.Foo Foo5690.foo

    let tryGetFoo (foo: Foo5691) : Foo5690 option =
        match foo with
        | Foo5691.Foo foo -> Some foo
        | Foo5691.Bar -> None
