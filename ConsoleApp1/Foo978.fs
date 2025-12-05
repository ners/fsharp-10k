namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo978 =
    | Foo of Foo977
    | Bar

[<RequireQualifiedAccess>]
module Foo978 =
    let foo: Foo978 = Foo978.Foo Foo977.foo

    let tryGetFoo (foo: Foo978) : Foo977 option =
        match foo with
        | Foo978.Foo foo -> Some foo
        | Foo978.Bar -> None
