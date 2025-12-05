namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2880 =
    | Foo of Foo2879
    | Bar

[<RequireQualifiedAccess>]
module Foo2880 =
    let foo: Foo2880 = Foo2880.Foo Foo2879.foo

    let tryGetFoo (foo: Foo2880) : Foo2879 option =
        match foo with
        | Foo2880.Foo foo -> Some foo
        | Foo2880.Bar -> None
