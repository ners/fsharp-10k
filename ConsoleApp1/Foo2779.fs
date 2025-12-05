namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2779 =
    | Foo of Foo2778
    | Bar

[<RequireQualifiedAccess>]
module Foo2779 =
    let foo: Foo2779 = Foo2779.Foo Foo2778.foo

    let tryGetFoo (foo: Foo2779) : Foo2778 option =
        match foo with
        | Foo2779.Foo foo -> Some foo
        | Foo2779.Bar -> None
