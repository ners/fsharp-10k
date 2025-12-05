namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3156 =
    | Foo of Foo3155
    | Bar

[<RequireQualifiedAccess>]
module Foo3156 =
    let foo: Foo3156 = Foo3156.Foo Foo3155.foo

    let tryGetFoo (foo: Foo3156) : Foo3155 option =
        match foo with
        | Foo3156.Foo foo -> Some foo
        | Foo3156.Bar -> None
