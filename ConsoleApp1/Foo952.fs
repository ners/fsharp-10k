namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo952 =
    | Foo of Foo951
    | Bar

[<RequireQualifiedAccess>]
module Foo952 =
    let foo: Foo952 = Foo952.Foo Foo951.foo

    let tryGetFoo (foo: Foo952) : Foo951 option =
        match foo with
        | Foo952.Foo foo -> Some foo
        | Foo952.Bar -> None
