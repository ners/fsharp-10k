namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3216 =
    | Foo of Foo3215
    | Bar

[<RequireQualifiedAccess>]
module Foo3216 =
    let foo: Foo3216 = Foo3216.Foo Foo3215.foo

    let tryGetFoo (foo: Foo3216) : Foo3215 option =
        match foo with
        | Foo3216.Foo foo -> Some foo
        | Foo3216.Bar -> None
