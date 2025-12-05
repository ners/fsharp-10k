namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo776 =
    | Foo of Foo775
    | Bar

[<RequireQualifiedAccess>]
module Foo776 =
    let foo: Foo776 = Foo776.Foo Foo775.foo

    let tryGetFoo (foo: Foo776) : Foo775 option =
        match foo with
        | Foo776.Foo foo -> Some foo
        | Foo776.Bar -> None
