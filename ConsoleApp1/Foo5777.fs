namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5777 =
    | Foo of Foo5776
    | Bar

[<RequireQualifiedAccess>]
module Foo5777 =
    let foo: Foo5777 = Foo5777.Foo Foo5776.foo

    let tryGetFoo (foo: Foo5777) : Foo5776 option =
        match foo with
        | Foo5777.Foo foo -> Some foo
        | Foo5777.Bar -> None
