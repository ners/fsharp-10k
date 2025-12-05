namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5352 =
    | Foo of Foo5351
    | Bar

[<RequireQualifiedAccess>]
module Foo5352 =
    let foo: Foo5352 = Foo5352.Foo Foo5351.foo

    let tryGetFoo (foo: Foo5352) : Foo5351 option =
        match foo with
        | Foo5352.Foo foo -> Some foo
        | Foo5352.Bar -> None
