namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2910 =
    | Foo of Foo2909
    | Bar

[<RequireQualifiedAccess>]
module Foo2910 =
    let foo: Foo2910 = Foo2910.Foo Foo2909.foo

    let tryGetFoo (foo: Foo2910) : Foo2909 option =
        match foo with
        | Foo2910.Foo foo -> Some foo
        | Foo2910.Bar -> None
