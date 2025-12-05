namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5709 =
    | Foo of Foo5708
    | Bar

[<RequireQualifiedAccess>]
module Foo5709 =
    let foo: Foo5709 = Foo5709.Foo Foo5708.foo

    let tryGetFoo (foo: Foo5709) : Foo5708 option =
        match foo with
        | Foo5709.Foo foo -> Some foo
        | Foo5709.Bar -> None
