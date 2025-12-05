namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo820 =
    | Foo of Foo819
    | Bar

[<RequireQualifiedAccess>]
module Foo820 =
    let foo: Foo820 = Foo820.Foo Foo819.foo

    let tryGetFoo (foo: Foo820) : Foo819 option =
        match foo with
        | Foo820.Foo foo -> Some foo
        | Foo820.Bar -> None
