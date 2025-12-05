namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4776 =
    | Foo of Foo4775
    | Bar

[<RequireQualifiedAccess>]
module Foo4776 =
    let foo: Foo4776 = Foo4776.Foo Foo4775.foo

    let tryGetFoo (foo: Foo4776) : Foo4775 option =
        match foo with
        | Foo4776.Foo foo -> Some foo
        | Foo4776.Bar -> None
