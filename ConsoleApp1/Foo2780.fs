namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2780 =
    | Foo of Foo2779
    | Bar

[<RequireQualifiedAccess>]
module Foo2780 =
    let foo: Foo2780 = Foo2780.Foo Foo2779.foo

    let tryGetFoo (foo: Foo2780) : Foo2779 option =
        match foo with
        | Foo2780.Foo foo -> Some foo
        | Foo2780.Bar -> None
