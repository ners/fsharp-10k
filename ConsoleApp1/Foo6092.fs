namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6092 =
    | Foo of Foo6091
    | Bar

[<RequireQualifiedAccess>]
module Foo6092 =
    let foo: Foo6092 = Foo6092.Foo Foo6091.foo

    let tryGetFoo (foo: Foo6092) : Foo6091 option =
        match foo with
        | Foo6092.Foo foo -> Some foo
        | Foo6092.Bar -> None
