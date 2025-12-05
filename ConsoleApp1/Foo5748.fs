namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5748 =
    | Foo of Foo5747
    | Bar

[<RequireQualifiedAccess>]
module Foo5748 =
    let foo: Foo5748 = Foo5748.Foo Foo5747.foo

    let tryGetFoo (foo: Foo5748) : Foo5747 option =
        match foo with
        | Foo5748.Foo foo -> Some foo
        | Foo5748.Bar -> None
