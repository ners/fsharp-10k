namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5808 =
    | Foo of Foo5807
    | Bar

[<RequireQualifiedAccess>]
module Foo5808 =
    let foo: Foo5808 = Foo5808.Foo Foo5807.foo

    let tryGetFoo (foo: Foo5808) : Foo5807 option =
        match foo with
        | Foo5808.Foo foo -> Some foo
        | Foo5808.Bar -> None
