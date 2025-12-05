namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3981 =
    | Foo of Foo3980
    | Bar

[<RequireQualifiedAccess>]
module Foo3981 =
    let foo: Foo3981 = Foo3981.Foo Foo3980.foo

    let tryGetFoo (foo: Foo3981) : Foo3980 option =
        match foo with
        | Foo3981.Foo foo -> Some foo
        | Foo3981.Bar -> None
