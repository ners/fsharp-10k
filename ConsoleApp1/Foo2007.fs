namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2007 =
    | Foo of Foo2006
    | Bar

[<RequireQualifiedAccess>]
module Foo2007 =
    let foo: Foo2007 = Foo2007.Foo Foo2006.foo

    let tryGetFoo (foo: Foo2007) : Foo2006 option =
        match foo with
        | Foo2007.Foo foo -> Some foo
        | Foo2007.Bar -> None
