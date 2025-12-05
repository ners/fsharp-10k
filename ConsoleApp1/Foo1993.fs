namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1993 =
    | Foo of Foo1992
    | Bar

[<RequireQualifiedAccess>]
module Foo1993 =
    let foo: Foo1993 = Foo1993.Foo Foo1992.foo

    let tryGetFoo (foo: Foo1993) : Foo1992 option =
        match foo with
        | Foo1993.Foo foo -> Some foo
        | Foo1993.Bar -> None
