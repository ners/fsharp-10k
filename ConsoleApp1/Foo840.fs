namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo840 =
    | Foo of Foo839
    | Bar

[<RequireQualifiedAccess>]
module Foo840 =
    let foo: Foo840 = Foo840.Foo Foo839.foo

    let tryGetFoo (foo: Foo840) : Foo839 option =
        match foo with
        | Foo840.Foo foo -> Some foo
        | Foo840.Bar -> None
