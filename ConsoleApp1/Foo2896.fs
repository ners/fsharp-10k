namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2896 =
    | Foo of Foo2895
    | Bar

[<RequireQualifiedAccess>]
module Foo2896 =
    let foo: Foo2896 = Foo2896.Foo Foo2895.foo

    let tryGetFoo (foo: Foo2896) : Foo2895 option =
        match foo with
        | Foo2896.Foo foo -> Some foo
        | Foo2896.Bar -> None
