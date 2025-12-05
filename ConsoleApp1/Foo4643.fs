namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4643 =
    | Foo of Foo4642
    | Bar

[<RequireQualifiedAccess>]
module Foo4643 =
    let foo: Foo4643 = Foo4643.Foo Foo4642.foo

    let tryGetFoo (foo: Foo4643) : Foo4642 option =
        match foo with
        | Foo4643.Foo foo -> Some foo
        | Foo4643.Bar -> None
