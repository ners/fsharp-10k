namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6652 =
    | Foo of Foo6651
    | Bar

[<RequireQualifiedAccess>]
module Foo6652 =
    let foo: Foo6652 = Foo6652.Foo Foo6651.foo

    let tryGetFoo (foo: Foo6652) : Foo6651 option =
        match foo with
        | Foo6652.Foo foo -> Some foo
        | Foo6652.Bar -> None
