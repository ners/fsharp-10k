namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2665 =
    | Foo of Foo2664
    | Bar

[<RequireQualifiedAccess>]
module Foo2665 =
    let foo: Foo2665 = Foo2665.Foo Foo2664.foo

    let tryGetFoo (foo: Foo2665) : Foo2664 option =
        match foo with
        | Foo2665.Foo foo -> Some foo
        | Foo2665.Bar -> None
