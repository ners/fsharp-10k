namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5508 =
    | Foo of Foo5507
    | Bar

[<RequireQualifiedAccess>]
module Foo5508 =
    let foo: Foo5508 = Foo5508.Foo Foo5507.foo

    let tryGetFoo (foo: Foo5508) : Foo5507 option =
        match foo with
        | Foo5508.Foo foo -> Some foo
        | Foo5508.Bar -> None
