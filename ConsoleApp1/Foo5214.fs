namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5214 =
    | Foo of Foo5213
    | Bar

[<RequireQualifiedAccess>]
module Foo5214 =
    let foo: Foo5214 = Foo5214.Foo Foo5213.foo

    let tryGetFoo (foo: Foo5214) : Foo5213 option =
        match foo with
        | Foo5214.Foo foo -> Some foo
        | Foo5214.Bar -> None
