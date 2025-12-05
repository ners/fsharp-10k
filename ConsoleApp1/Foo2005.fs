namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2005 =
    | Foo of Foo2004
    | Bar

[<RequireQualifiedAccess>]
module Foo2005 =
    let foo: Foo2005 = Foo2005.Foo Foo2004.foo

    let tryGetFoo (foo: Foo2005) : Foo2004 option =
        match foo with
        | Foo2005.Foo foo -> Some foo
        | Foo2005.Bar -> None
