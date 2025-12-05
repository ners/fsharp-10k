namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2745 =
    | Foo of Foo2744
    | Bar

[<RequireQualifiedAccess>]
module Foo2745 =
    let foo: Foo2745 = Foo2745.Foo Foo2744.foo

    let tryGetFoo (foo: Foo2745) : Foo2744 option =
        match foo with
        | Foo2745.Foo foo -> Some foo
        | Foo2745.Bar -> None
