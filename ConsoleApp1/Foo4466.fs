namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4466 =
    | Foo of Foo4465
    | Bar

[<RequireQualifiedAccess>]
module Foo4466 =
    let foo: Foo4466 = Foo4466.Foo Foo4465.foo

    let tryGetFoo (foo: Foo4466) : Foo4465 option =
        match foo with
        | Foo4466.Foo foo -> Some foo
        | Foo4466.Bar -> None
