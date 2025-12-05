namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo821 =
    | Foo of Foo820
    | Bar

[<RequireQualifiedAccess>]
module Foo821 =
    let foo: Foo821 = Foo821.Foo Foo820.foo

    let tryGetFoo (foo: Foo821) : Foo820 option =
        match foo with
        | Foo821.Foo foo -> Some foo
        | Foo821.Bar -> None
