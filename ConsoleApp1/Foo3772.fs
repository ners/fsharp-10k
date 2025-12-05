namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3772 =
    | Foo of Foo3771
    | Bar

[<RequireQualifiedAccess>]
module Foo3772 =
    let foo: Foo3772 = Foo3772.Foo Foo3771.foo

    let tryGetFoo (foo: Foo3772) : Foo3771 option =
        match foo with
        | Foo3772.Foo foo -> Some foo
        | Foo3772.Bar -> None
