namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo705 =
    | Foo of Foo704
    | Bar

[<RequireQualifiedAccess>]
module Foo705 =
    let foo: Foo705 = Foo705.Foo Foo704.foo

    let tryGetFoo (foo: Foo705) : Foo704 option =
        match foo with
        | Foo705.Foo foo -> Some foo
        | Foo705.Bar -> None
