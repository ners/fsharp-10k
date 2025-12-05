namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2909 =
    | Foo of Foo2908
    | Bar

[<RequireQualifiedAccess>]
module Foo2909 =
    let foo: Foo2909 = Foo2909.Foo Foo2908.foo

    let tryGetFoo (foo: Foo2909) : Foo2908 option =
        match foo with
        | Foo2909.Foo foo -> Some foo
        | Foo2909.Bar -> None
