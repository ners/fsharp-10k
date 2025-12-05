namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5456 =
    | Foo of Foo5455
    | Bar

[<RequireQualifiedAccess>]
module Foo5456 =
    let foo: Foo5456 = Foo5456.Foo Foo5455.foo

    let tryGetFoo (foo: Foo5456) : Foo5455 option =
        match foo with
        | Foo5456.Foo foo -> Some foo
        | Foo5456.Bar -> None
