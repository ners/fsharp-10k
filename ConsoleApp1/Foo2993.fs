namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2993 =
    | Foo of Foo2992
    | Bar

[<RequireQualifiedAccess>]
module Foo2993 =
    let foo: Foo2993 = Foo2993.Foo Foo2992.foo

    let tryGetFoo (foo: Foo2993) : Foo2992 option =
        match foo with
        | Foo2993.Foo foo -> Some foo
        | Foo2993.Bar -> None
