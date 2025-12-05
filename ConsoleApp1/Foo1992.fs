namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1992 =
    | Foo of Foo1991
    | Bar

[<RequireQualifiedAccess>]
module Foo1992 =
    let foo: Foo1992 = Foo1992.Foo Foo1991.foo

    let tryGetFoo (foo: Foo1992) : Foo1991 option =
        match foo with
        | Foo1992.Foo foo -> Some foo
        | Foo1992.Bar -> None
