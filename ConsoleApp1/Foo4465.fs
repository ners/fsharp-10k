namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4465 =
    | Foo of Foo4464
    | Bar

[<RequireQualifiedAccess>]
module Foo4465 =
    let foo: Foo4465 = Foo4465.Foo Foo4464.foo

    let tryGetFoo (foo: Foo4465) : Foo4464 option =
        match foo with
        | Foo4465.Foo foo -> Some foo
        | Foo4465.Bar -> None
