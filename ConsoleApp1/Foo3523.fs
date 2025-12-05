namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3523 =
    | Foo of Foo3522
    | Bar

[<RequireQualifiedAccess>]
module Foo3523 =
    let foo: Foo3523 = Foo3523.Foo Foo3522.foo

    let tryGetFoo (foo: Foo3523) : Foo3522 option =
        match foo with
        | Foo3523.Foo foo -> Some foo
        | Foo3523.Bar -> None
