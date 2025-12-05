namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3918 =
    | Foo of Foo3917
    | Bar

[<RequireQualifiedAccess>]
module Foo3918 =
    let foo: Foo3918 = Foo3918.Foo Foo3917.foo

    let tryGetFoo (foo: Foo3918) : Foo3917 option =
        match foo with
        | Foo3918.Foo foo -> Some foo
        | Foo3918.Bar -> None
