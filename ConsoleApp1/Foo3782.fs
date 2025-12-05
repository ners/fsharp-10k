namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3782 =
    | Foo of Foo3781
    | Bar

[<RequireQualifiedAccess>]
module Foo3782 =
    let foo: Foo3782 = Foo3782.Foo Foo3781.foo

    let tryGetFoo (foo: Foo3782) : Foo3781 option =
        match foo with
        | Foo3782.Foo foo -> Some foo
        | Foo3782.Bar -> None
