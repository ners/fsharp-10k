namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5749 =
    | Foo of Foo5748
    | Bar

[<RequireQualifiedAccess>]
module Foo5749 =
    let foo: Foo5749 = Foo5749.Foo Foo5748.foo

    let tryGetFoo (foo: Foo5749) : Foo5748 option =
        match foo with
        | Foo5749.Foo foo -> Some foo
        | Foo5749.Bar -> None
