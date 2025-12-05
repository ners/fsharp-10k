namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5884 =
    | Foo of Foo5883
    | Bar

[<RequireQualifiedAccess>]
module Foo5884 =
    let foo: Foo5884 = Foo5884.Foo Foo5883.foo

    let tryGetFoo (foo: Foo5884) : Foo5883 option =
        match foo with
        | Foo5884.Foo foo -> Some foo
        | Foo5884.Bar -> None
