namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5586 =
    | Foo of Foo5585
    | Bar

[<RequireQualifiedAccess>]
module Foo5586 =
    let foo: Foo5586 = Foo5586.Foo Foo5585.foo

    let tryGetFoo (foo: Foo5586) : Foo5585 option =
        match foo with
        | Foo5586.Foo foo -> Some foo
        | Foo5586.Bar -> None
