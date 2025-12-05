namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2900 =
    | Foo of Foo2899
    | Bar

[<RequireQualifiedAccess>]
module Foo2900 =
    let foo: Foo2900 = Foo2900.Foo Foo2899.foo

    let tryGetFoo (foo: Foo2900) : Foo2899 option =
        match foo with
        | Foo2900.Foo foo -> Some foo
        | Foo2900.Bar -> None
