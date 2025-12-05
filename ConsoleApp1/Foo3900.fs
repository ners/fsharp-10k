namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3900 =
    | Foo of Foo3899
    | Bar

[<RequireQualifiedAccess>]
module Foo3900 =
    let foo: Foo3900 = Foo3900.Foo Foo3899.foo

    let tryGetFoo (foo: Foo3900) : Foo3899 option =
        match foo with
        | Foo3900.Foo foo -> Some foo
        | Foo3900.Bar -> None
