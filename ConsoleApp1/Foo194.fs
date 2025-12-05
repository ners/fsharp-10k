namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo194 =
    | Foo of Foo193
    | Bar

[<RequireQualifiedAccess>]
module Foo194 =
    let foo: Foo194 = Foo194.Foo Foo193.foo

    let tryGetFoo (foo: Foo194) : Foo193 option =
        match foo with
        | Foo194.Foo foo -> Some foo
        | Foo194.Bar -> None
