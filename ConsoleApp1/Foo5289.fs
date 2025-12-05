namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5289 =
    | Foo of Foo5288
    | Bar

[<RequireQualifiedAccess>]
module Foo5289 =
    let foo: Foo5289 = Foo5289.Foo Foo5288.foo

    let tryGetFoo (foo: Foo5289) : Foo5288 option =
        match foo with
        | Foo5289.Foo foo -> Some foo
        | Foo5289.Bar -> None
