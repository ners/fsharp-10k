namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5776 =
    | Foo of Foo5775
    | Bar

[<RequireQualifiedAccess>]
module Foo5776 =
    let foo: Foo5776 = Foo5776.Foo Foo5775.foo

    let tryGetFoo (foo: Foo5776) : Foo5775 option =
        match foo with
        | Foo5776.Foo foo -> Some foo
        | Foo5776.Bar -> None
