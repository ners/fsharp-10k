namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3954 =
    | Foo of Foo3953
    | Bar

[<RequireQualifiedAccess>]
module Foo3954 =
    let foo: Foo3954 = Foo3954.Foo Foo3953.foo

    let tryGetFoo (foo: Foo3954) : Foo3953 option =
        match foo with
        | Foo3954.Foo foo -> Some foo
        | Foo3954.Bar -> None
