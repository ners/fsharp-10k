namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo478 =
    | Foo of Foo477
    | Bar

[<RequireQualifiedAccess>]
module Foo478 =
    let foo: Foo478 = Foo478.Foo Foo477.foo

    let tryGetFoo (foo: Foo478) : Foo477 option =
        match foo with
        | Foo478.Foo foo -> Some foo
        | Foo478.Bar -> None
