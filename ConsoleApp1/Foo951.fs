namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo951 =
    | Foo of Foo950
    | Bar

[<RequireQualifiedAccess>]
module Foo951 =
    let foo: Foo951 = Foo951.Foo Foo950.foo

    let tryGetFoo (foo: Foo951) : Foo950 option =
        match foo with
        | Foo951.Foo foo -> Some foo
        | Foo951.Bar -> None
