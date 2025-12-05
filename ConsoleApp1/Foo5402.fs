namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5402 =
    | Foo of Foo5401
    | Bar

[<RequireQualifiedAccess>]
module Foo5402 =
    let foo: Foo5402 = Foo5402.Foo Foo5401.foo

    let tryGetFoo (foo: Foo5402) : Foo5401 option =
        match foo with
        | Foo5402.Foo foo -> Some foo
        | Foo5402.Bar -> None
