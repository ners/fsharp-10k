namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3805 =
    | Foo of Foo3804
    | Bar

[<RequireQualifiedAccess>]
module Foo3805 =
    let foo: Foo3805 = Foo3805.Foo Foo3804.foo

    let tryGetFoo (foo: Foo3805) : Foo3804 option =
        match foo with
        | Foo3805.Foo foo -> Some foo
        | Foo3805.Bar -> None
