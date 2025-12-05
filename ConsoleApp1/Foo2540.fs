namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2540 =
    | Foo of Foo2539
    | Bar

[<RequireQualifiedAccess>]
module Foo2540 =
    let foo: Foo2540 = Foo2540.Foo Foo2539.foo

    let tryGetFoo (foo: Foo2540) : Foo2539 option =
        match foo with
        | Foo2540.Foo foo -> Some foo
        | Foo2540.Bar -> None
