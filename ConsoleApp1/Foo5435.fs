namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5435 =
    | Foo of Foo5434
    | Bar

[<RequireQualifiedAccess>]
module Foo5435 =
    let foo: Foo5435 = Foo5435.Foo Foo5434.foo

    let tryGetFoo (foo: Foo5435) : Foo5434 option =
        match foo with
        | Foo5435.Foo foo -> Some foo
        | Foo5435.Bar -> None
