namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3079 =
    | Foo of Foo3078
    | Bar

[<RequireQualifiedAccess>]
module Foo3079 =
    let foo: Foo3079 = Foo3079.Foo Foo3078.foo

    let tryGetFoo (foo: Foo3079) : Foo3078 option =
        match foo with
        | Foo3079.Foo foo -> Some foo
        | Foo3079.Bar -> None
