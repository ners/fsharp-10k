namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2068 =
    | Foo of Foo2067
    | Bar

[<RequireQualifiedAccess>]
module Foo2068 =
    let foo: Foo2068 = Foo2068.Foo Foo2067.foo

    let tryGetFoo (foo: Foo2068) : Foo2067 option =
        match foo with
        | Foo2068.Foo foo -> Some foo
        | Foo2068.Bar -> None
