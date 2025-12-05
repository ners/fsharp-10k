namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5668 =
    | Foo of Foo5667
    | Bar

[<RequireQualifiedAccess>]
module Foo5668 =
    let foo: Foo5668 = Foo5668.Foo Foo5667.foo

    let tryGetFoo (foo: Foo5668) : Foo5667 option =
        match foo with
        | Foo5668.Foo foo -> Some foo
        | Foo5668.Bar -> None
