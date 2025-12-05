namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2000 =
    | Foo of Foo1999
    | Bar

[<RequireQualifiedAccess>]
module Foo2000 =
    let foo: Foo2000 = Foo2000.Foo Foo1999.foo

    let tryGetFoo (foo: Foo2000) : Foo1999 option =
        match foo with
        | Foo2000.Foo foo -> Some foo
        | Foo2000.Bar -> None
