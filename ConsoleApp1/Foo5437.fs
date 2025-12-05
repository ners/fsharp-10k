namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5437 =
    | Foo of Foo5436
    | Bar

[<RequireQualifiedAccess>]
module Foo5437 =
    let foo: Foo5437 = Foo5437.Foo Foo5436.foo

    let tryGetFoo (foo: Foo5437) : Foo5436 option =
        match foo with
        | Foo5437.Foo foo -> Some foo
        | Foo5437.Bar -> None
