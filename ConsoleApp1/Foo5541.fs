namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5541 =
    | Foo of Foo5540
    | Bar

[<RequireQualifiedAccess>]
module Foo5541 =
    let foo: Foo5541 = Foo5541.Foo Foo5540.foo

    let tryGetFoo (foo: Foo5541) : Foo5540 option =
        match foo with
        | Foo5541.Foo foo -> Some foo
        | Foo5541.Bar -> None
