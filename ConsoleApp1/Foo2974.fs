namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2974 =
    | Foo of Foo2973
    | Bar

[<RequireQualifiedAccess>]
module Foo2974 =
    let foo: Foo2974 = Foo2974.Foo Foo2973.foo

    let tryGetFoo (foo: Foo2974) : Foo2973 option =
        match foo with
        | Foo2974.Foo foo -> Some foo
        | Foo2974.Bar -> None
