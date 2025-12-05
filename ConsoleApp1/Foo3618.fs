namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3618 =
    | Foo of Foo3617
    | Bar

[<RequireQualifiedAccess>]
module Foo3618 =
    let foo: Foo3618 = Foo3618.Foo Foo3617.foo

    let tryGetFoo (foo: Foo3618) : Foo3617 option =
        match foo with
        | Foo3618.Foo foo -> Some foo
        | Foo3618.Bar -> None
