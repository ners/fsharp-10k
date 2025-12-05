namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2689 =
    | Foo of Foo2688
    | Bar

[<RequireQualifiedAccess>]
module Foo2689 =
    let foo: Foo2689 = Foo2689.Foo Foo2688.foo

    let tryGetFoo (foo: Foo2689) : Foo2688 option =
        match foo with
        | Foo2689.Foo foo -> Some foo
        | Foo2689.Bar -> None
