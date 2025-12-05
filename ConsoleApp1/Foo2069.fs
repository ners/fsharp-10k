namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2069 =
    | Foo of Foo2068
    | Bar

[<RequireQualifiedAccess>]
module Foo2069 =
    let foo: Foo2069 = Foo2069.Foo Foo2068.foo

    let tryGetFoo (foo: Foo2069) : Foo2068 option =
        match foo with
        | Foo2069.Foo foo -> Some foo
        | Foo2069.Bar -> None
