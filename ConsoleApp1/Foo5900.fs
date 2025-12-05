namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5900 =
    | Foo of Foo5899
    | Bar

[<RequireQualifiedAccess>]
module Foo5900 =
    let foo: Foo5900 = Foo5900.Foo Foo5899.foo

    let tryGetFoo (foo: Foo5900) : Foo5899 option =
        match foo with
        | Foo5900.Foo foo -> Some foo
        | Foo5900.Bar -> None
