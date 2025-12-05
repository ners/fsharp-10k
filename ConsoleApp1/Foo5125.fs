namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5125 =
    | Foo of Foo5124
    | Bar

[<RequireQualifiedAccess>]
module Foo5125 =
    let foo: Foo5125 = Foo5125.Foo Foo5124.foo

    let tryGetFoo (foo: Foo5125) : Foo5124 option =
        match foo with
        | Foo5125.Foo foo -> Some foo
        | Foo5125.Bar -> None
