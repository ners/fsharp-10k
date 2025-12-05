namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo140 =
    | Foo of Foo139
    | Bar

[<RequireQualifiedAccess>]
module Foo140 =
    let foo: Foo140 = Foo140.Foo Foo139.foo

    let tryGetFoo (foo: Foo140) : Foo139 option =
        match foo with
        | Foo140.Foo foo -> Some foo
        | Foo140.Bar -> None
