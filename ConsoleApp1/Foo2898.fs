namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2898 =
    | Foo of Foo2897
    | Bar

[<RequireQualifiedAccess>]
module Foo2898 =
    let foo: Foo2898 = Foo2898.Foo Foo2897.foo

    let tryGetFoo (foo: Foo2898) : Foo2897 option =
        match foo with
        | Foo2898.Foo foo -> Some foo
        | Foo2898.Bar -> None
