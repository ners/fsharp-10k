namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2808 =
    | Foo of Foo2807
    | Bar

[<RequireQualifiedAccess>]
module Foo2808 =
    let foo: Foo2808 = Foo2808.Foo Foo2807.foo

    let tryGetFoo (foo: Foo2808) : Foo2807 option =
        match foo with
        | Foo2808.Foo foo -> Some foo
        | Foo2808.Bar -> None
