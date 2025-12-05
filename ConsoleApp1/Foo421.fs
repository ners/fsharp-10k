namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo421 =
    | Foo of Foo420
    | Bar

[<RequireQualifiedAccess>]
module Foo421 =
    let foo: Foo421 = Foo421.Foo Foo420.foo

    let tryGetFoo (foo: Foo421) : Foo420 option =
        match foo with
        | Foo421.Foo foo -> Some foo
        | Foo421.Bar -> None
