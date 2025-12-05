namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5457 =
    | Foo of Foo5456
    | Bar

[<RequireQualifiedAccess>]
module Foo5457 =
    let foo: Foo5457 = Foo5457.Foo Foo5456.foo

    let tryGetFoo (foo: Foo5457) : Foo5456 option =
        match foo with
        | Foo5457.Foo foo -> Some foo
        | Foo5457.Bar -> None
