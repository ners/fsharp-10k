namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo123 =
    | Foo of Foo122
    | Bar

[<RequireQualifiedAccess>]
module Foo123 =
    let foo: Foo123 = Foo123.Foo Foo122.foo

    let tryGetFoo (foo: Foo123) : Foo122 option =
        match foo with
        | Foo123.Foo foo -> Some foo
        | Foo123.Bar -> None
