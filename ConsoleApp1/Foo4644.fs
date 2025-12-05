namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4644 =
    | Foo of Foo4643
    | Bar

[<RequireQualifiedAccess>]
module Foo4644 =
    let foo: Foo4644 = Foo4644.Foo Foo4643.foo

    let tryGetFoo (foo: Foo4644) : Foo4643 option =
        match foo with
        | Foo4644.Foo foo -> Some foo
        | Foo4644.Bar -> None
