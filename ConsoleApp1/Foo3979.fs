namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3979 =
    | Foo of Foo3978
    | Bar

[<RequireQualifiedAccess>]
module Foo3979 =
    let foo: Foo3979 = Foo3979.Foo Foo3978.foo

    let tryGetFoo (foo: Foo3979) : Foo3978 option =
        match foo with
        | Foo3979.Foo foo -> Some foo
        | Foo3979.Bar -> None
