namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9753 =
    | Foo of Foo9752
    | Bar

[<RequireQualifiedAccess>]
module Foo9753 =
    let foo: Foo9753 = Foo9753.Foo Foo9752.foo

    let tryGetFoo (foo: Foo9753) : Foo9752 option =
        match foo with
        | Foo9753.Foo foo -> Some foo
        | Foo9753.Bar -> None
