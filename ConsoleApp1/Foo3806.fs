namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3806 =
    | Foo of Foo3805
    | Bar

[<RequireQualifiedAccess>]
module Foo3806 =
    let foo: Foo3806 = Foo3806.Foo Foo3805.foo

    let tryGetFoo (foo: Foo3806) : Foo3805 option =
        match foo with
        | Foo3806.Foo foo -> Some foo
        | Foo3806.Bar -> None
