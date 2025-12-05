namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3953 =
    | Foo of Foo3952
    | Bar

[<RequireQualifiedAccess>]
module Foo3953 =
    let foo: Foo3953 = Foo3953.Foo Foo3952.foo

    let tryGetFoo (foo: Foo3953) : Foo3952 option =
        match foo with
        | Foo3953.Foo foo -> Some foo
        | Foo3953.Bar -> None
