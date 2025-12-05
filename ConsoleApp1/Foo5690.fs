namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5690 =
    | Foo of Foo5689
    | Bar

[<RequireQualifiedAccess>]
module Foo5690 =
    let foo: Foo5690 = Foo5690.Foo Foo5689.foo

    let tryGetFoo (foo: Foo5690) : Foo5689 option =
        match foo with
        | Foo5690.Foo foo -> Some foo
        | Foo5690.Bar -> None
