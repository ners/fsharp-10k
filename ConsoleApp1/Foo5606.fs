namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5606 =
    | Foo of Foo5605
    | Bar

[<RequireQualifiedAccess>]
module Foo5606 =
    let foo: Foo5606 = Foo5606.Foo Foo5605.foo

    let tryGetFoo (foo: Foo5606) : Foo5605 option =
        match foo with
        | Foo5606.Foo foo -> Some foo
        | Foo5606.Bar -> None
