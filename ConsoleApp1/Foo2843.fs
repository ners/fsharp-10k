namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2843 =
    | Foo of Foo2842
    | Bar

[<RequireQualifiedAccess>]
module Foo2843 =
    let foo: Foo2843 = Foo2843.Foo Foo2842.foo

    let tryGetFoo (foo: Foo2843) : Foo2842 option =
        match foo with
        | Foo2843.Foo foo -> Some foo
        | Foo2843.Bar -> None
