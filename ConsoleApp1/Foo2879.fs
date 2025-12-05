namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2879 =
    | Foo of Foo2878
    | Bar

[<RequireQualifiedAccess>]
module Foo2879 =
    let foo: Foo2879 = Foo2879.Foo Foo2878.foo

    let tryGetFoo (foo: Foo2879) : Foo2878 option =
        match foo with
        | Foo2879.Foo foo -> Some foo
        | Foo2879.Bar -> None
