namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2758 =
    | Foo of Foo2757
    | Bar

[<RequireQualifiedAccess>]
module Foo2758 =
    let foo: Foo2758 = Foo2758.Foo Foo2757.foo

    let tryGetFoo (foo: Foo2758) : Foo2757 option =
        match foo with
        | Foo2758.Foo foo -> Some foo
        | Foo2758.Bar -> None
