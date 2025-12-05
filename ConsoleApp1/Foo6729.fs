namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6729 =
    | Foo of Foo6728
    | Bar

[<RequireQualifiedAccess>]
module Foo6729 =
    let foo: Foo6729 = Foo6729.Foo Foo6728.foo

    let tryGetFoo (foo: Foo6729) : Foo6728 option =
        match foo with
        | Foo6729.Foo foo -> Some foo
        | Foo6729.Bar -> None
