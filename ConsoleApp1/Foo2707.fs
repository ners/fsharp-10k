namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2707 =
    | Foo of Foo2706
    | Bar

[<RequireQualifiedAccess>]
module Foo2707 =
    let foo: Foo2707 = Foo2707.Foo Foo2706.foo

    let tryGetFoo (foo: Foo2707) : Foo2706 option =
        match foo with
        | Foo2707.Foo foo -> Some foo
        | Foo2707.Bar -> None
