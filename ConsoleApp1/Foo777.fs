namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo777 =
    | Foo of Foo776
    | Bar

[<RequireQualifiedAccess>]
module Foo777 =
    let foo: Foo777 = Foo777.Foo Foo776.foo

    let tryGetFoo (foo: Foo777) : Foo776 option =
        match foo with
        | Foo777.Foo foo -> Some foo
        | Foo777.Bar -> None
