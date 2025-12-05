namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8015 =
    | Foo of Foo8014
    | Bar

[<RequireQualifiedAccess>]
module Foo8015 =
    let foo: Foo8015 = Foo8015.Foo Foo8014.foo

    let tryGetFoo (foo: Foo8015) : Foo8014 option =
        match foo with
        | Foo8015.Foo foo -> Some foo
        | Foo8015.Bar -> None
