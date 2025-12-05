namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5620 =
    | Foo of Foo5619
    | Bar

[<RequireQualifiedAccess>]
module Foo5620 =
    let foo: Foo5620 = Foo5620.Foo Foo5619.foo

    let tryGetFoo (foo: Foo5620) : Foo5619 option =
        match foo with
        | Foo5620.Foo foo -> Some foo
        | Foo5620.Bar -> None
