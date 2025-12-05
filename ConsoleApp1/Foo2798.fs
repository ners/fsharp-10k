namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2798 =
    | Foo of Foo2797
    | Bar

[<RequireQualifiedAccess>]
module Foo2798 =
    let foo: Foo2798 = Foo2798.Foo Foo2797.foo

    let tryGetFoo (foo: Foo2798) : Foo2797 option =
        match foo with
        | Foo2798.Foo foo -> Some foo
        | Foo2798.Bar -> None
