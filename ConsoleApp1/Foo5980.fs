namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5980 =
    | Foo of Foo5979
    | Bar

[<RequireQualifiedAccess>]
module Foo5980 =
    let foo: Foo5980 = Foo5980.Foo Foo5979.foo

    let tryGetFoo (foo: Foo5980) : Foo5979 option =
        match foo with
        | Foo5980.Foo foo -> Some foo
        | Foo5980.Bar -> None
