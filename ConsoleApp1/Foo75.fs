namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo75 =
    | Foo of Foo74
    | Bar

[<RequireQualifiedAccess>]
module Foo75 =
    let foo: Foo75 = Foo75.Foo Foo74.foo

    let tryGetFoo (foo: Foo75) : Foo74 option =
        match foo with
        | Foo75.Foo foo -> Some foo
        | Foo75.Bar -> None
