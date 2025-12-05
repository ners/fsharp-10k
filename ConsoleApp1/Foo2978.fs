namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2978 =
    | Foo of Foo2977
    | Bar

[<RequireQualifiedAccess>]
module Foo2978 =
    let foo: Foo2978 = Foo2978.Foo Foo2977.foo

    let tryGetFoo (foo: Foo2978) : Foo2977 option =
        match foo with
        | Foo2978.Foo foo -> Some foo
        | Foo2978.Bar -> None
