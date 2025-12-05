namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3158 =
    | Foo of Foo3157
    | Bar

[<RequireQualifiedAccess>]
module Foo3158 =
    let foo: Foo3158 = Foo3158.Foo Foo3157.foo

    let tryGetFoo (foo: Foo3158) : Foo3157 option =
        match foo with
        | Foo3158.Foo foo -> Some foo
        | Foo3158.Bar -> None
