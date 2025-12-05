namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo42 =
    | Foo of Foo41
    | Bar

[<RequireQualifiedAccess>]
module Foo42 =
    let foo: Foo42 = Foo42.Foo Foo41.foo

    let tryGetFoo (foo: Foo42) : Foo41 option =
        match foo with
        | Foo42.Foo foo -> Some foo
        | Foo42.Bar -> None
