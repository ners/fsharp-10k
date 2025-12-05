namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2815 =
    | Foo of Foo2814
    | Bar

[<RequireQualifiedAccess>]
module Foo2815 =
    let foo: Foo2815 = Foo2815.Foo Foo2814.foo

    let tryGetFoo (foo: Foo2815) : Foo2814 option =
        match foo with
        | Foo2815.Foo foo -> Some foo
        | Foo2815.Bar -> None
