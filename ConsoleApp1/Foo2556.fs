namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2556 =
    | Foo of Foo2555
    | Bar

[<RequireQualifiedAccess>]
module Foo2556 =
    let foo: Foo2556 = Foo2556.Foo Foo2555.foo

    let tryGetFoo (foo: Foo2556) : Foo2555 option =
        match foo with
        | Foo2556.Foo foo -> Some foo
        | Foo2556.Bar -> None
