namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2739 =
    | Foo of Foo2738
    | Bar

[<RequireQualifiedAccess>]
module Foo2739 =
    let foo: Foo2739 = Foo2739.Foo Foo2738.foo

    let tryGetFoo (foo: Foo2739) : Foo2738 option =
        match foo with
        | Foo2739.Foo foo -> Some foo
        | Foo2739.Bar -> None
