namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo980 =
    | Foo of Foo979
    | Bar

[<RequireQualifiedAccess>]
module Foo980 =
    let foo: Foo980 = Foo980.Foo Foo979.foo

    let tryGetFoo (foo: Foo980) : Foo979 option =
        match foo with
        | Foo980.Foo foo -> Some foo
        | Foo980.Bar -> None
