namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2924 =
    | Foo of Foo2923
    | Bar

[<RequireQualifiedAccess>]
module Foo2924 =
    let foo: Foo2924 = Foo2924.Foo Foo2923.foo

    let tryGetFoo (foo: Foo2924) : Foo2923 option =
        match foo with
        | Foo2924.Foo foo -> Some foo
        | Foo2924.Bar -> None
