namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4238 =
    | Foo of Foo4237
    | Bar

[<RequireQualifiedAccess>]
module Foo4238 =
    let foo: Foo4238 = Foo4238.Foo Foo4237.foo

    let tryGetFoo (foo: Foo4238) : Foo4237 option =
        match foo with
        | Foo4238.Foo foo -> Some foo
        | Foo4238.Bar -> None
