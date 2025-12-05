namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5169 =
    | Foo of Foo5168
    | Bar

[<RequireQualifiedAccess>]
module Foo5169 =
    let foo: Foo5169 = Foo5169.Foo Foo5168.foo

    let tryGetFoo (foo: Foo5169) : Foo5168 option =
        match foo with
        | Foo5169.Foo foo -> Some foo
        | Foo5169.Bar -> None
