namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5686 =
    | Foo of Foo5685
    | Bar

[<RequireQualifiedAccess>]
module Foo5686 =
    let foo: Foo5686 = Foo5686.Foo Foo5685.foo

    let tryGetFoo (foo: Foo5686) : Foo5685 option =
        match foo with
        | Foo5686.Foo foo -> Some foo
        | Foo5686.Bar -> None
