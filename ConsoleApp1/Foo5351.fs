namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5351 =
    | Foo of Foo5350
    | Bar

[<RequireQualifiedAccess>]
module Foo5351 =
    let foo: Foo5351 = Foo5351.Foo Foo5350.foo

    let tryGetFoo (foo: Foo5351) : Foo5350 option =
        match foo with
        | Foo5351.Foo foo -> Some foo
        | Foo5351.Bar -> None
