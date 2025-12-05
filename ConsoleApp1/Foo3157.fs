namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3157 =
    | Foo of Foo3156
    | Bar

[<RequireQualifiedAccess>]
module Foo3157 =
    let foo: Foo3157 = Foo3157.Foo Foo3156.foo

    let tryGetFoo (foo: Foo3157) : Foo3156 option =
        match foo with
        | Foo3157.Foo foo -> Some foo
        | Foo3157.Bar -> None
