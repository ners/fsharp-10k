namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2814 =
    | Foo of Foo2813
    | Bar

[<RequireQualifiedAccess>]
module Foo2814 =
    let foo: Foo2814 = Foo2814.Foo Foo2813.foo

    let tryGetFoo (foo: Foo2814) : Foo2813 option =
        match foo with
        | Foo2814.Foo foo -> Some foo
        | Foo2814.Bar -> None
