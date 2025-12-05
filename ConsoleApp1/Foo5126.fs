namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5126 =
    | Foo of Foo5125
    | Bar

[<RequireQualifiedAccess>]
module Foo5126 =
    let foo: Foo5126 = Foo5126.Foo Foo5125.foo

    let tryGetFoo (foo: Foo5126) : Foo5125 option =
        match foo with
        | Foo5126.Foo foo -> Some foo
        | Foo5126.Bar -> None
