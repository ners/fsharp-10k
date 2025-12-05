namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5951 =
    | Foo of Foo5950
    | Bar

[<RequireQualifiedAccess>]
module Foo5951 =
    let foo: Foo5951 = Foo5951.Foo Foo5950.foo

    let tryGetFoo (foo: Foo5951) : Foo5950 option =
        match foo with
        | Foo5951.Foo foo -> Some foo
        | Foo5951.Bar -> None
