namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6419 =
    | Foo of Foo6418
    | Bar

[<RequireQualifiedAccess>]
module Foo6419 =
    let foo: Foo6419 = Foo6419.Foo Foo6418.foo

    let tryGetFoo (foo: Foo6419) : Foo6418 option =
        match foo with
        | Foo6419.Foo foo -> Some foo
        | Foo6419.Bar -> None
