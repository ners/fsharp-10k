namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4032 =
    | Foo of Foo4031
    | Bar

[<RequireQualifiedAccess>]
module Foo4032 =
    let foo: Foo4032 = Foo4032.Foo Foo4031.foo

    let tryGetFoo (foo: Foo4032) : Foo4031 option =
        match foo with
        | Foo4032.Foo foo -> Some foo
        | Foo4032.Bar -> None
