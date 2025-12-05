namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3524 =
    | Foo of Foo3523
    | Bar

[<RequireQualifiedAccess>]
module Foo3524 =
    let foo: Foo3524 = Foo3524.Foo Foo3523.foo

    let tryGetFoo (foo: Foo3524) : Foo3523 option =
        match foo with
        | Foo3524.Foo foo -> Some foo
        | Foo3524.Bar -> None
