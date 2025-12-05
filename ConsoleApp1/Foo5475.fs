namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5475 =
    | Foo of Foo5474
    | Bar

[<RequireQualifiedAccess>]
module Foo5475 =
    let foo: Foo5475 = Foo5475.Foo Foo5474.foo

    let tryGetFoo (foo: Foo5475) : Foo5474 option =
        match foo with
        | Foo5475.Foo foo -> Some foo
        | Foo5475.Bar -> None
