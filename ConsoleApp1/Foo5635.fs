namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5635 =
    | Foo of Foo5634
    | Bar

[<RequireQualifiedAccess>]
module Foo5635 =
    let foo: Foo5635 = Foo5635.Foo Foo5634.foo

    let tryGetFoo (foo: Foo5635) : Foo5634 option =
        match foo with
        | Foo5635.Foo foo -> Some foo
        | Foo5635.Bar -> None
