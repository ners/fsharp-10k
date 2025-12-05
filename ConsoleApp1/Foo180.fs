namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo180 =
    | Foo of Foo179
    | Bar

[<RequireQualifiedAccess>]
module Foo180 =
    let foo: Foo180 = Foo180.Foo Foo179.foo

    let tryGetFoo (foo: Foo180) : Foo179 option =
        match foo with
        | Foo180.Foo foo -> Some foo
        | Foo180.Bar -> None
