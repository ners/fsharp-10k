namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3028 =
    | Foo of Foo3027
    | Bar

[<RequireQualifiedAccess>]
module Foo3028 =
    let foo: Foo3028 = Foo3028.Foo Foo3027.foo

    let tryGetFoo (foo: Foo3028) : Foo3027 option =
        match foo with
        | Foo3028.Foo foo -> Some foo
        | Foo3028.Bar -> None
