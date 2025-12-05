namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2002 =
    | Foo of Foo2001
    | Bar

[<RequireQualifiedAccess>]
module Foo2002 =
    let foo: Foo2002 = Foo2002.Foo Foo2001.foo

    let tryGetFoo (foo: Foo2002) : Foo2001 option =
        match foo with
        | Foo2002.Foo foo -> Some foo
        | Foo2002.Bar -> None
