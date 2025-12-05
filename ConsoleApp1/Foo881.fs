namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo881 =
    | Foo of Foo880
    | Bar

[<RequireQualifiedAccess>]
module Foo881 =
    let foo: Foo881 = Foo881.Foo Foo880.foo

    let tryGetFoo (foo: Foo881) : Foo880 option =
        match foo with
        | Foo881.Foo foo -> Some foo
        | Foo881.Bar -> None
