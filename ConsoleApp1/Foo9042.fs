namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9042 =
    | Foo of Foo9041
    | Bar

[<RequireQualifiedAccess>]
module Foo9042 =
    let foo: Foo9042 = Foo9042.Foo Foo9041.foo

    let tryGetFoo (foo: Foo9042) : Foo9041 option =
        match foo with
        | Foo9042.Foo foo -> Some foo
        | Foo9042.Bar -> None
