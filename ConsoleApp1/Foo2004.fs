namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2004 =
    | Foo of Foo2003
    | Bar

[<RequireQualifiedAccess>]
module Foo2004 =
    let foo: Foo2004 = Foo2004.Foo Foo2003.foo

    let tryGetFoo (foo: Foo2004) : Foo2003 option =
        match foo with
        | Foo2004.Foo foo -> Some foo
        | Foo2004.Bar -> None
