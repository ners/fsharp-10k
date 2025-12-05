namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2690 =
    | Foo of Foo2689
    | Bar

[<RequireQualifiedAccess>]
module Foo2690 =
    let foo: Foo2690 = Foo2690.Foo Foo2689.foo

    let tryGetFoo (foo: Foo2690) : Foo2689 option =
        match foo with
        | Foo2690.Foo foo -> Some foo
        | Foo2690.Bar -> None
