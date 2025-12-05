namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2781 =
    | Foo of Foo2780
    | Bar

[<RequireQualifiedAccess>]
module Foo2781 =
    let foo: Foo2781 = Foo2781.Foo Foo2780.foo

    let tryGetFoo (foo: Foo2781) : Foo2780 option =
        match foo with
        | Foo2781.Foo foo -> Some foo
        | Foo2781.Bar -> None
