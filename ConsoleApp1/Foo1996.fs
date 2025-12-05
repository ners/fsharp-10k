namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1996 =
    | Foo of Foo1995
    | Bar

[<RequireQualifiedAccess>]
module Foo1996 =
    let foo: Foo1996 = Foo1996.Foo Foo1995.foo

    let tryGetFoo (foo: Foo1996) : Foo1995 option =
        match foo with
        | Foo1996.Foo foo -> Some foo
        | Foo1996.Bar -> None
