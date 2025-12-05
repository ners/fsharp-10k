namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2795 =
    | Foo of Foo2794
    | Bar

[<RequireQualifiedAccess>]
module Foo2795 =
    let foo: Foo2795 = Foo2795.Foo Foo2794.foo

    let tryGetFoo (foo: Foo2795) : Foo2794 option =
        match foo with
        | Foo2795.Foo foo -> Some foo
        | Foo2795.Bar -> None
