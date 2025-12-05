namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5273 =
    | Foo of Foo5272
    | Bar

[<RequireQualifiedAccess>]
module Foo5273 =
    let foo: Foo5273 = Foo5273.Foo Foo5272.foo

    let tryGetFoo (foo: Foo5273) : Foo5272 option =
        match foo with
        | Foo5273.Foo foo -> Some foo
        | Foo5273.Bar -> None
