namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3111 =
    | Foo of Foo3110
    | Bar

[<RequireQualifiedAccess>]
module Foo3111 =
    let foo: Foo3111 = Foo3111.Foo Foo3110.foo

    let tryGetFoo (foo: Foo3111) : Foo3110 option =
        match foo with
        | Foo3111.Foo foo -> Some foo
        | Foo3111.Bar -> None
