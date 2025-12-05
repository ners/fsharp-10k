namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8421 =
    | Foo of Foo8420
    | Bar

[<RequireQualifiedAccess>]
module Foo8421 =
    let foo: Foo8421 = Foo8421.Foo Foo8420.foo

    let tryGetFoo (foo: Foo8421) : Foo8420 option =
        match foo with
        | Foo8421.Foo foo -> Some foo
        | Foo8421.Bar -> None
