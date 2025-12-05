namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5530 =
    | Foo of Foo5529
    | Bar

[<RequireQualifiedAccess>]
module Foo5530 =
    let foo: Foo5530 = Foo5530.Foo Foo5529.foo

    let tryGetFoo (foo: Foo5530) : Foo5529 option =
        match foo with
        | Foo5530.Foo foo -> Some foo
        | Foo5530.Bar -> None
