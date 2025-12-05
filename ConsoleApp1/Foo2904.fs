namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2904 =
    | Foo of Foo2903
    | Bar

[<RequireQualifiedAccess>]
module Foo2904 =
    let foo: Foo2904 = Foo2904.Foo Foo2903.foo

    let tryGetFoo (foo: Foo2904) : Foo2903 option =
        match foo with
        | Foo2904.Foo foo -> Some foo
        | Foo2904.Bar -> None
