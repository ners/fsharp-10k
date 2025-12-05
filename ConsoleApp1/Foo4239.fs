namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4239 =
    | Foo of Foo4238
    | Bar

[<RequireQualifiedAccess>]
module Foo4239 =
    let foo: Foo4239 = Foo4239.Foo Foo4238.foo

    let tryGetFoo (foo: Foo4239) : Foo4238 option =
        match foo with
        | Foo4239.Foo foo -> Some foo
        | Foo4239.Bar -> None
