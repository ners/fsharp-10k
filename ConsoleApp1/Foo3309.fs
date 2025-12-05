namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3309 =
    | Foo of Foo3308
    | Bar

[<RequireQualifiedAccess>]
module Foo3309 =
    let foo: Foo3309 = Foo3309.Foo Foo3308.foo

    let tryGetFoo (foo: Foo3309) : Foo3308 option =
        match foo with
        | Foo3309.Foo foo -> Some foo
        | Foo3309.Bar -> None
