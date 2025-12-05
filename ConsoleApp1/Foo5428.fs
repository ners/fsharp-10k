namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5428 =
    | Foo of Foo5427
    | Bar

[<RequireQualifiedAccess>]
module Foo5428 =
    let foo: Foo5428 = Foo5428.Foo Foo5427.foo

    let tryGetFoo (foo: Foo5428) : Foo5427 option =
        match foo with
        | Foo5428.Foo foo -> Some foo
        | Foo5428.Bar -> None
