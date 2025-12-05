namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2480 =
    | Foo of Foo2479
    | Bar

[<RequireQualifiedAccess>]
module Foo2480 =
    let foo: Foo2480 = Foo2480.Foo Foo2479.foo

    let tryGetFoo (foo: Foo2480) : Foo2479 option =
        match foo with
        | Foo2480.Foo foo -> Some foo
        | Foo2480.Bar -> None
