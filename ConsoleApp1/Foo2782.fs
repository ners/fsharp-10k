namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2782 =
    | Foo of Foo2781
    | Bar

[<RequireQualifiedAccess>]
module Foo2782 =
    let foo: Foo2782 = Foo2782.Foo Foo2781.foo

    let tryGetFoo (foo: Foo2782) : Foo2781 option =
        match foo with
        | Foo2782.Foo foo -> Some foo
        | Foo2782.Bar -> None
