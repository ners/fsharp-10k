namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5438 =
    | Foo of Foo5437
    | Bar

[<RequireQualifiedAccess>]
module Foo5438 =
    let foo: Foo5438 = Foo5438.Foo Foo5437.foo

    let tryGetFoo (foo: Foo5438) : Foo5437 option =
        match foo with
        | Foo5438.Foo foo -> Some foo
        | Foo5438.Bar -> None
