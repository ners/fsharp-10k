namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo897 =
    | Foo of Foo896
    | Bar

[<RequireQualifiedAccess>]
module Foo897 =
    let foo: Foo897 = Foo897.Foo Foo896.foo

    let tryGetFoo (foo: Foo897) : Foo896 option =
        match foo with
        | Foo897.Foo foo -> Some foo
        | Foo897.Bar -> None
