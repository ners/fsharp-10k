namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4101 =
    | Foo of Foo4100
    | Bar

[<RequireQualifiedAccess>]
module Foo4101 =
    let foo: Foo4101 = Foo4101.Foo Foo4100.foo

    let tryGetFoo (foo: Foo4101) : Foo4100 option =
        match foo with
        | Foo4101.Foo foo -> Some foo
        | Foo4101.Bar -> None
