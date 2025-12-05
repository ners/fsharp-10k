namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo971 =
    | Foo of Foo970
    | Bar

[<RequireQualifiedAccess>]
module Foo971 =
    let foo: Foo971 = Foo971.Foo Foo970.foo

    let tryGetFoo (foo: Foo971) : Foo970 option =
        match foo with
        | Foo971.Foo foo -> Some foo
        | Foo971.Bar -> None
