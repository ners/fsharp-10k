namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2799 =
    | Foo of Foo2798
    | Bar

[<RequireQualifiedAccess>]
module Foo2799 =
    let foo: Foo2799 = Foo2799.Foo Foo2798.foo

    let tryGetFoo (foo: Foo2799) : Foo2798 option =
        match foo with
        | Foo2799.Foo foo -> Some foo
        | Foo2799.Bar -> None
