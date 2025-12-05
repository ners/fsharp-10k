namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6147 =
    | Foo of Foo6146
    | Bar

[<RequireQualifiedAccess>]
module Foo6147 =
    let foo: Foo6147 = Foo6147.Foo Foo6146.foo

    let tryGetFoo (foo: Foo6147) : Foo6146 option =
        match foo with
        | Foo6147.Foo foo -> Some foo
        | Foo6147.Bar -> None
