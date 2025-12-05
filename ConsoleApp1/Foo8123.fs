namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8123 =
    | Foo of Foo8122
    | Bar

[<RequireQualifiedAccess>]
module Foo8123 =
    let foo: Foo8123 = Foo8123.Foo Foo8122.foo

    let tryGetFoo (foo: Foo8123) : Foo8122 option =
        match foo with
        | Foo8123.Foo foo -> Some foo
        | Foo8123.Bar -> None
