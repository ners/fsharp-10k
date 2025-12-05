namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo591 =
    | Foo of Foo590
    | Bar

[<RequireQualifiedAccess>]
module Foo591 =
    let foo: Foo591 = Foo591.Foo Foo590.foo

    let tryGetFoo (foo: Foo591) : Foo590 option =
        match foo with
        | Foo591.Foo foo -> Some foo
        | Foo591.Bar -> None
