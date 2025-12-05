namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2951 =
    | Foo of Foo2950
    | Bar

[<RequireQualifiedAccess>]
module Foo2951 =
    let foo: Foo2951 = Foo2951.Foo Foo2950.foo

    let tryGetFoo (foo: Foo2951) : Foo2950 option =
        match foo with
        | Foo2951.Foo foo -> Some foo
        | Foo2951.Bar -> None
