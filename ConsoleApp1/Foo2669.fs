namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2669 =
    | Foo of Foo2668
    | Bar

[<RequireQualifiedAccess>]
module Foo2669 =
    let foo: Foo2669 = Foo2669.Foo Foo2668.foo

    let tryGetFoo (foo: Foo2669) : Foo2668 option =
        match foo with
        | Foo2669.Foo foo -> Some foo
        | Foo2669.Bar -> None
