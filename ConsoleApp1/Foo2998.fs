namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2998 =
    | Foo of Foo2997
    | Bar

[<RequireQualifiedAccess>]
module Foo2998 =
    let foo: Foo2998 = Foo2998.Foo Foo2997.foo

    let tryGetFoo (foo: Foo2998) : Foo2997 option =
        match foo with
        | Foo2998.Foo foo -> Some foo
        | Foo2998.Bar -> None
