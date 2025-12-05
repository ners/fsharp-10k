namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3923 =
    | Foo of Foo3922
    | Bar

[<RequireQualifiedAccess>]
module Foo3923 =
    let foo: Foo3923 = Foo3923.Foo Foo3922.foo

    let tryGetFoo (foo: Foo3923) : Foo3922 option =
        match foo with
        | Foo3923.Foo foo -> Some foo
        | Foo3923.Bar -> None
