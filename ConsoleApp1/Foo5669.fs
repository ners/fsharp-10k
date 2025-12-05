namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5669 =
    | Foo of Foo5668
    | Bar

[<RequireQualifiedAccess>]
module Foo5669 =
    let foo: Foo5669 = Foo5669.Foo Foo5668.foo

    let tryGetFoo (foo: Foo5669) : Foo5668 option =
        match foo with
        | Foo5669.Foo foo -> Some foo
        | Foo5669.Bar -> None
