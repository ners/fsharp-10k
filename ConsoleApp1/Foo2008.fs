namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2008 =
    | Foo of Foo2007
    | Bar

[<RequireQualifiedAccess>]
module Foo2008 =
    let foo: Foo2008 = Foo2008.Foo Foo2007.foo

    let tryGetFoo (foo: Foo2008) : Foo2007 option =
        match foo with
        | Foo2008.Foo foo -> Some foo
        | Foo2008.Bar -> None
