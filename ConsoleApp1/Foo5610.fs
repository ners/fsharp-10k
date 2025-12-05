namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5610 =
    | Foo of Foo5609
    | Bar

[<RequireQualifiedAccess>]
module Foo5610 =
    let foo: Foo5610 = Foo5610.Foo Foo5609.foo

    let tryGetFoo (foo: Foo5610) : Foo5609 option =
        match foo with
        | Foo5610.Foo foo -> Some foo
        | Foo5610.Bar -> None
