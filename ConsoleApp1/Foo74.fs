namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo74 =
    | Foo of Foo73
    | Bar

[<RequireQualifiedAccess>]
module Foo74 =
    let foo: Foo74 = Foo74.Foo Foo73.foo

    let tryGetFoo (foo: Foo74) : Foo73 option =
        match foo with
        | Foo74.Foo foo -> Some foo
        | Foo74.Bar -> None
