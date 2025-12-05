namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2072 =
    | Foo of Foo2071
    | Bar

[<RequireQualifiedAccess>]
module Foo2072 =
    let foo: Foo2072 = Foo2072.Foo Foo2071.foo

    let tryGetFoo (foo: Foo2072) : Foo2071 option =
        match foo with
        | Foo2072.Foo foo -> Some foo
        | Foo2072.Bar -> None
