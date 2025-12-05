namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1997 =
    | Foo of Foo1996
    | Bar

[<RequireQualifiedAccess>]
module Foo1997 =
    let foo: Foo1997 = Foo1997.Foo Foo1996.foo

    let tryGetFoo (foo: Foo1997) : Foo1996 option =
        match foo with
        | Foo1997.Foo foo -> Some foo
        | Foo1997.Bar -> None
