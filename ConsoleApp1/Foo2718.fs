namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2718 =
    | Foo of Foo2717
    | Bar

[<RequireQualifiedAccess>]
module Foo2718 =
    let foo: Foo2718 = Foo2718.Foo Foo2717.foo

    let tryGetFoo (foo: Foo2718) : Foo2717 option =
        match foo with
        | Foo2718.Foo foo -> Some foo
        | Foo2718.Bar -> None
