namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo202 =
    | Foo of Foo201
    | Bar

[<RequireQualifiedAccess>]
module Foo202 =
    let foo: Foo202 = Foo202.Foo Foo201.foo

    let tryGetFoo (foo: Foo202) : Foo201 option =
        match foo with
        | Foo202.Foo foo -> Some foo
        | Foo202.Bar -> None
