namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8970 =
    | Foo of Foo8969
    | Bar

[<RequireQualifiedAccess>]
module Foo8970 =
    let foo: Foo8970 = Foo8970.Foo Foo8969.foo

    let tryGetFoo (foo: Foo8970) : Foo8969 option =
        match foo with
        | Foo8970.Foo foo -> Some foo
        | Foo8970.Bar -> None
