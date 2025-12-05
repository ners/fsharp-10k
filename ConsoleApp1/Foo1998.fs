namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1998 =
    | Foo of Foo1997
    | Bar

[<RequireQualifiedAccess>]
module Foo1998 =
    let foo: Foo1998 = Foo1998.Foo Foo1997.foo

    let tryGetFoo (foo: Foo1998) : Foo1997 option =
        match foo with
        | Foo1998.Foo foo -> Some foo
        | Foo1998.Bar -> None
