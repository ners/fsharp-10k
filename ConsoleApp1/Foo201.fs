namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo201 =
    | Foo of Foo200
    | Bar

[<RequireQualifiedAccess>]
module Foo201 =
    let foo: Foo201 = Foo201.Foo Foo200.foo

    let tryGetFoo (foo: Foo201) : Foo200 option =
        match foo with
        | Foo201.Foo foo -> Some foo
        | Foo201.Bar -> None
